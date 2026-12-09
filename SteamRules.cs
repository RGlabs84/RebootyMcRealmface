using System;
using System.Globalization;
using System.Reflection;
using HarmonyLib;

namespace RebootyMcRealmface
{
    /// <summary>
    /// A few numbers as Steam server rules (A2S_RULES): rb_up (hours), rb_mem (GB), rb_n (players), rb_rs (minutes to a planned
    /// restart, -1 none), rb_v (mod version). Never names: anyone can query a server's rules.
    /// The dedicated server inits SteamGameServer at boot whatever the backend (decompile SteamManager.Awake, server lines
    /// 92400-92412), but vanilla never calls SetKeyValue, and whether the values reach A2S at all (and whether a -crossplay server
    /// answers A2S) is NOT ASSESSED: libs-Tools has no note either way and it needs a live probe.
    /// Called by reflection, as Wonderland's PlayerCapGovernor calls SteamGameServer, so a missing Steam API is a no-op, not a crash.
    /// </summary>
    internal static class SteamRules
    {
        private static MethodInfo? _set;
        private static bool _looked, _failedOnce;

        internal static void Set(Snapshot s)
        {
            if (!_looked)
            {
                _looked = true;
                Type? t = AccessTools.TypeByName("Steamworks.SteamGameServer");
                _set = t?.GetMethod("SetKeyValue", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string), typeof(string) }, null);
                Plugin.Log.LogInfo(_set != null ? "[Steam] server rules will be published (rb_up, rb_mem, rb_n, rb_rs, rb_sd, rb_v)" : "[Steam] SteamGameServer.SetKeyValue not found: no server rules");
            }
            if (_set == null || !SteamManager.Initialized)
            {
                return;
            }
            try
            {
                Put("rb_up", s.UpH.ToString("0.0", CultureInfo.InvariantCulture));
                Put("rb_mem", s.MemGB >= 0 ? s.MemGB.ToString("0.0", CultureInfo.InvariantCulture) : "");
                Put("rb_n", s.People.Count.ToString(CultureInfo.InvariantCulture));
                Put("rb_rs", s.Going ? "0" : (s.RestartInMin?.ToString(CultureInfo.InvariantCulture) ?? "-1"));
                Put("rb_sd", s.Shutdown && (s.Going || s.RestartInMin != null) ? "1" : "0"); // rb_rs counts down to a shutdown, not a restart
                Put("rb_v", Plugin.ModVersion);
            }
            catch (Exception e)
            {
                if (!_failedOnce)
                {
                    _failedOnce = true;
                    Plugin.Log.LogWarning($"[Steam] server rules failed ({e.GetBaseException().Message}); will keep trying quietly");
                }
            }
        }

        private static void Put(string key, string value) => _set!.Invoke(null, new object[] { key, value });
    }
}
