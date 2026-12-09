using System;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using ServerSync;
using UnityEngine;

namespace RebootyMcRealmface
{
    /// <summary>
    /// RebootyMcRealmface: a server-only Valheim mod. Shell forked from TortalPortal Lite's Plugin.cs (Awake / Update / config
    /// hot-reload poll). It does three things on a dedicated server and nothing anywhere else:
    ///   - writes BepInEx/config/RebootyMcRealmface/status.json every StatusIntervalSeconds (the Watchy McRealmface widget reads it
    ///     over FTP or SFTP, which rented hosts such as G-Portal give);
    ///   - sets a few Steam server rules (A2S_RULES) for a query-port reader;
    ///   - restarts the server: on uptime, on memory, at daily times or on request (a file dropped in the same folder), with
    ///     warnings to every player in the admin's chosen language, a world save, then a quit the host restarts from;
    ///   - on request (0.2.0): shuts down for good, changes its own settings after checking them, posts to this realm's Discord webhook.
    /// Server authoritative by construction: there is no client part and nothing a client says is read.
    /// </summary>
    [BepInPlugin(ModGUID, ModName, ModVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string ModGUID = "wubarrk.rebootymcrealmface";
        public const string ModName = "RebootyMcRealmface";
        public const string ModVersion = "0.2.0";

        internal static Plugin Instance { get; private set; } = null!;
        internal static ManualLogSource Log { get; private set; } = null!;
        internal static ConfigSync Sync { get; private set; } = null!;

        /// <summary>Wall clock at load: uptime and "empty for" use real time, because the world clock (ZNet.GetTime) stands still
        /// while the server is empty (libs-Tools HEADLESS-AND-EMPTY-SERVER-FACTS.md section 2).</summary>
        internal static readonly DateTime StartedUtc = DateTime.UtcNow;

        internal static string Folder => Path.Combine(Paths.ConfigPath, ModName);

        private const float ConfigPollInterval = 5f;
        private float _configPoll, _tick, _status;
        private DateTime _configStamp;
        private Restarter _restarter = null!;

        private void Awake()
        {
            Instance = this;
            Log = Logger;
            Sync = new ConfigSync(ModGUID)
            {
                DisplayName = ModName,
                CurrentVersion = ModVersion,
                MinimumRequiredVersion = ModVersion,
                ModRequired = false, // server-only: a client without it must never be turned away
            };
            Settings.Bind(Config, Sync);
            _configStamp = ConfigStamp();
            _restarter = new Restarter();
            try { Directory.CreateDirectory(Folder); }
            catch (Exception e) { Log.LogWarning($"cannot create {Folder}: {e.Message}"); }
            Log.LogInfo($"{ModName} {ModVersion} loaded. It works only on a dedicated server; on a client or a hosted game it stays idle.");
        }

        private static bool OnDedicatedServer => ZNet.instance != null && ZNet.instance.IsServer() && ZNet.instance.IsDedicated()
                                                 && SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;

        private void Update()
        {
            PollConfig();
            if (!OnDedicatedServer)
            {
                return;
            }
            float dt = Time.unscaledDeltaTime;
            _tick += dt;
            _status += dt;
            if (_tick >= 1f)
            {
                _tick = 0f;
                try { _restarter.Tick(DateTime.UtcNow); }
                catch (Exception e) { Log.LogWarning($"[Restarter] {e.GetType().Name}: {e.Message}"); }
            }
            if (_status >= Settings.StatusIntervalSeconds.Value)
            {
                _status = 0f;
                Publish();
            }
        }

        /// <summary>The status file and the Steam rules, from one snapshot.</summary>
        internal void Publish()
        {
            try
            {
                var snap = Snapshot.Take(_restarter, DateTime.UtcNow);
                if (Settings.StatusFileEnabled.Value)
                {
                    StatusFile.Write(snap);
                }
                if (Settings.SteamRulesEnabled.Value)
                {
                    SteamRules.Set(snap);
                }
            }
            catch (Exception e)
            {
                Log.LogWarning($"[Status] {e.GetType().Name}: {e.Message}");
            }
        }

        /// <summary>Admins edit the .cfg on a running server; the change is picked up without a restart (TortalPortal Lite's poll).</summary>
        private void PollConfig()
        {
            _configPoll += Time.unscaledDeltaTime;
            if (_configPoll < ConfigPollInterval)
            {
                return;
            }
            _configPoll = 0f;
            ReloadIfChanged();
        }

        /// <summary>Settings changed by the mod itself: first take in a hand edit not yet read (or saving would undo it), then save once and
        /// remember the file's new time, so that our own save is not taken for an edit.</summary>
        internal void ChangeSettings(Action change)
        {
            ReloadIfChanged();
            bool save = Config.SaveOnConfigSet;
            Config.SaveOnConfigSet = false;
            try { change(); Config.Save(); }
            catch (Exception e) { Log.LogWarning($"[Settings] {e.GetType().Name}: {e.Message}"); }
            finally { Config.SaveOnConfigSet = save; _configStamp = ConfigStamp(); }
        }

        private void ReloadIfChanged()
        {
            try
            {
                DateTime stamp = ConfigStamp();
                if (stamp == _configStamp)
                {
                    return;
                }
                bool save = Config.SaveOnConfigSet;
                Config.SaveOnConfigSet = false;
                try { Config.Reload(); }
                finally { Config.SaveOnConfigSet = save; }
                _configStamp = ConfigStamp();
                Log.LogInfo("config file changed on disk: settings reloaded.");
            }
            catch (Exception e)
            {
                Log.LogWarning($"config reload failed: {e.Message}");
            }
        }

        private DateTime ConfigStamp()
        {
            try { return File.Exists(Config.ConfigFilePath) ? File.GetLastWriteTimeUtc(Config.ConfigFilePath) : DateTime.MinValue; }
            catch { return DateTime.MinValue; }
        }
    }
}
