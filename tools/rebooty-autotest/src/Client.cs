// RebootyAutoTest's checks: the real client joins a dedicated server running RebootyMcRealmface and shows what only a player can.
// The server runs with RestarterEnabled, MaxUptimeHours 0.01, OnlyWhenEmpty, EmptyMinutes 0, MinUptimeMinutes 5 (so the uptime rule comes
// due 5 minutes after load, once this client is in: with 0 the empty server restarted itself before the client joined, run 2026-12-08),
// WarnMinutes 10,5,1, English warnings (run-client.ps1 writes that config). The driver reads the server's status.json and drops
// the request files into the server's config folder, as an admin would over FTP.
//   P  the status lists this player, with name and platform
//   H  a due restart waits while a player is on (no restart for 60 s; the verdict says "1 player(s) online")
//   W  restart-request.txt "2": planned, the status says so, and this player is warned "in 2 minutes" (the real time left)
//   C  restart-cancel.txt: the plan is called off; no restart and no "restarting now" in the 150 s after
//   R  restart-request.txt "1": the one-minute warning, then "restarting now", then the server goes (it saves and quits; the
//      runner checks the save and the exit code)
// With RB_END=shutdown (run-client.ps1 -End shutdown, 0.2.0; restarter off, a local webhook) it runs J, P and instead of the rest:
//   S  shutdown-request.txt "2": planned as a shutdown, this player is warned "shutting down in 2 minutes"; restart-cancel.txt calls it off
//   Z  shutdown-request.txt "1": the one-minute warning, "shutting down now", then the server goes (the runner checks exit code 0)
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace RebootyAutoTest
{
    public partial class AutoTest
    {
        static string MpTarget => Environment.GetEnvironmentVariable("RB_MP_TARGET");
        static string ServerFolder => Environment.GetEnvironmentVariable("RB_SERVER_FOLDER");
        const string CharacterFile = "rebootyautotest", CharacterName = "Rebootytester";

        static PlayerProfile EnsureCharacter()
        {
            var profile = new PlayerProfile(CharacterFile, FileHelpers.FileSource.Local);
            if (!profile.Load())
            {
                profile = new PlayerProfile(CharacterFile, FileHelpers.FileSource.Local);
                profile.SetName(CharacterName);
            }
            profile.m_firstSpawn = false;
            profile.Save();
            return profile;
        }

        IEnumerator PhaseA()
        {
            bool modHere = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("wubarrk.rebootymcrealmface");
            Check(!modHere, "the client has no RebootyMcRealmface", modHere ? "the mod is loaded on the client: this run would not show a server-only mod" : "server-only: the client carries only this driver");
            Check(!string.IsNullOrEmpty(MpTarget) && Directory.Exists(ServerFolder ?? ""), "the run's server is set", $"target {(string.IsNullOrEmpty(MpTarget) ? "missing" : "set")}, server folder {(Directory.Exists(ServerFolder ?? "") ? "found" : "missing")}");
            yield break;
        }

        IEnumerator Join()
        {
            var profile = EnsureCharacter();
            Game.SetProfile(profile.GetFilename(), profile.m_fileSource);
            string target = MpTarget;
            int c = target.LastIndexOf(':');
            string pw = Environment.GetEnvironmentVariable("RB_MP_PASSWORD") ?? "";
            typeof(FejdStartup).GetProperty("ServerPassword", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                .GetSetMethod(true).Invoke(null, new object[] { pw });
            ZNet.m_onlineBackend = OnlineBackendType.Steamworks;
            ZNet.SetServer(false, false, false, "", pw, null);
            ZNet.SetServerHost(target.Substring(0, c), int.Parse(target.Substring(c + 1), IC), OnlineBackendType.Steamworks);
            FejdStartup.instance.LoadMainScene();
            float t0 = Time.realtimeSinceStartup;
            yield return WaitFor(() => Player.m_localPlayer != null && ZoneSystem.instance != null && ZoneSystem.instance.IsActiveAreaLoaded() && !Player.m_localPlayer.IsTeleporting(), 600f);
            if (!waitOk) { Result("FAIL", "join", $"not in the server's world within 600 s (status {ZNet.GetConnectionStatus()})"); yield break; }
            Result("PASS", "join", $"in the server's world after {Time.realtimeSinceStartup - t0:0} s as {CharacterName}");
            yield return Sec(4f);
            Player.m_localPlayer.SetGodMode(true);
            inWorld = true;
        }

        // ------------------------------------------------------------------------------------------ the server's status file

        /// <summary>The server's status, or null. The mod replaces the file every beat, so a read can land on the swap: it is tried
        /// three times, and a check never passes on a null (first client run, 2026-12-08: two checks read an empty status).</summary>
        static JObject Server()
        {
            for (int i = 0; i < 3; i++)
            {
                try { return (JObject)((JArray)JObject.Parse(File.ReadAllText(Path.Combine(ServerFolder, "status.json")))["servers"])[0]; }
                catch { System.Threading.Thread.Sleep(150); }
            }
            return null;
        }

        static string Verdict(JObject s) => (string)s?["verdict"] ?? "";

        static void Drop(string name, string body)
        {
            File.WriteAllText(Path.Combine(ServerFolder, name), body);
            Log($"dropped {name} ({body}) into the server's config folder");
        }

        static bool Connected => ZNet.instance != null && ZNet.GetConnectionStatus() == ZNet.ConnectionStatus.Connected && Player.m_localPlayer != null;

        IEnumerator PhaseP()
        {
            JObject s = null;
            yield return WaitFor(() => (s = Server()) != null && (int?)s["players"] == 1 && s["who"] is JArray w && w.Count == 1, 60f);
            string who = s?["who"]?.ToString(Newtonsoft.Json.Formatting.None) ?? "no status";
            var me = (s?["who"] as JArray)?.FirstOrDefault() as JObject;
            Check(waitOk, "the status counts this player", $"players {(int?)s?["players"]}, who {who}");
            Check((string)me?["name"] == CharacterName, "the status names this player", $"name '{(string)me?["name"]}', want '{CharacterName}'");
            Check((string)me?["platform"] == "PC", "the status gives the platform", $"platform '{(string)me?["platform"]}' (a Steam client is PC)");
        }

        IEnumerator PhaseH()
        {
            JObject s = null;
            yield return WaitFor(() => Verdict(s = Server()).StartsWith("due (up "), 420f);
            Check(waitOk && Verdict(s).Contains("1 player(s) online"), "a due restart waits while a player is on", $"verdict '{Verdict(s)}'");
            int mark = MessageMark();
            float t0 = Time.realtimeSinceStartup;
            yield return WaitFor(() => !Connected, 60f);
            var now = Server();
            Check(!waitOk && now != null && Verdict(now).StartsWith("due (up "), "no restart in the next 60 s with this player on", waitOk ? $"disconnected after {Time.realtimeSinceStartup - t0:0} s" : $"still on, verdict '{Verdict(now)}'");
            Check(MessagesSince(mark).Count == 0, "no warning while it only waits", MessagesSince(mark).Count == 0 ? "no centre message" : string.Join(" | ", MessagesSince(mark)));
        }

        IEnumerator PhaseW()
        {
            int mark = MessageMark();
            Drop("restart-request.txt", "2");
            JObject s = null;
            yield return WaitFor(() => Verdict(s = Server()).StartsWith("planned restart at") && (int?)s["restartInMin"] is int m && m >= 1 && m <= 2, 30f);
            Check(waitOk, "the status shows the planned restart", $"verdict '{Verdict(s)}', restartInMin {(int?)s?["restartInMin"]}");
            yield return WaitFor(() => MessagesSince(mark).Count > 0, 30f);
            string got = MessagesSince(mark).FirstOrDefault() ?? "(none)";
            yield return Shot("warn-2-minutes", keepHud: true);   // the message on the player's screen, for the store page and the review
            Check(got == "Server restart in 2 minutes.", "this player is warned with the time really left", $"centre message '{got}', want 'Server restart in 2 minutes.'");
        }

        IEnumerator PhaseC()
        {
            int mark = MessageMark();
            Drop("restart-cancel.txt", "cancel");
            JObject s = null;
            yield return WaitFor(() => (s = Server()) != null && Verdict(s).StartsWith("due (up ") && s["restartInMin"] == null, 30f);
            Check(waitOk, "the plan is called off", $"verdict '{Verdict(s)}'");
            float t0 = Time.realtimeSinceStartup;
            yield return WaitFor(() => !Connected, 150f);
            var after150 = Server();
            Check(!waitOk && after150 != null && !Verdict(after150).StartsWith("planned"), "no restart in the 150 s after (past the cancelled time)", waitOk ? $"disconnected after {Time.realtimeSinceStartup - t0:0} s" : $"still on, verdict '{Verdict(after150)}'");
            var after = MessagesSince(mark);
            Check(after.Count == 0, "no more warnings after the cancel", after.Count == 0 ? "no centre message" : string.Join(" | ", after));
        }

        IEnumerator PhaseR()
        {
            int mark = MessageMark();
            Drop("restart-request.txt", "1");
            yield return WaitFor(() => MessagesSince(mark).Contains("Server restart in 1 minute. Find a safe spot!"), 30f);
            if (waitOk) yield return Shot("warn-1-minute", keepHud: true);
            Check(waitOk, "the one-minute warning reaches this player", string.Join(" | ", MessagesSince(mark).DefaultIfEmpty("(none)")));
            yield return WaitFor(() => MessagesSince(mark).Contains("Server restarting now. The world is saved. Back in a moment!"), 100f);
            if (waitOk) yield return Shot("restarting-now", keepHud: true);
            Check(waitOk, "\"restarting now\" reaches this player", string.Join(" | ", MessagesSince(mark).DefaultIfEmpty("(none)")));
            float t0 = Time.realtimeSinceStartup;
            yield return WaitFor(() => !Connected, 60f);
            Check(waitOk, "then the server goes", waitOk ? $"disconnected {Time.realtimeSinceStartup - t0:0} s after the last warning" : "still connected 60 s later");
            File.WriteAllText(Path.Combine(Out, "restart-seen.txt"), DateTime.UtcNow.ToString("o", IC));
        }

        IEnumerator PhaseS()
        {
            int mark = MessageMark();
            Drop("shutdown-request.txt", "2");
            JObject s = null;
            yield return WaitFor(() => Verdict(s = Server()).StartsWith("planned shutdown at") && (string)s["plan"] == "shutdown" && (int?)s["restartInMin"] is int m && m >= 1 && m <= 2, 30f);
            Check(waitOk, "the status shows a planned shutdown, not a restart", $"verdict '{Verdict(s)}', plan '{(string)s?["plan"]}'");
            yield return WaitFor(() => MessagesSince(mark).Count > 0, 30f);
            string got = MessagesSince(mark).FirstOrDefault() ?? "(none)";
            yield return Shot("warn-shutdown-2-minutes", keepHud: true);
            Check(got == "Server shutting down in 2 minutes.", "this player is warned of the shutdown with the time really left", $"centre message '{got}'");
            mark = MessageMark();
            Drop("restart-cancel.txt", "cancel");
            yield return WaitFor(() => (s = Server()) != null && s["plan"] == null && s["restartInMin"] == null, 30f);
            Check(waitOk, "the planned shutdown is called off", $"verdict '{Verdict(s)}'");
            yield return WaitFor(() => !Connected, 150f);
            Check(!waitOk, "no shutdown in the 150 s after (past the cancelled time)", waitOk ? "disconnected" : "still on");
            Check(MessagesSince(mark).Count == 0, "no more shutdown warnings after the cancel", string.Join(" | ", MessagesSince(mark).DefaultIfEmpty("no centre message")));
        }

        IEnumerator PhaseZ()
        {
            int mark = MessageMark();
            Drop("shutdown-request.txt", "1");
            yield return WaitFor(() => MessagesSince(mark).Contains("Server shutting down in 1 minute. Find a safe spot!"), 30f);
            Check(waitOk, "the one-minute shutdown warning reaches this player", string.Join(" | ", MessagesSince(mark).DefaultIfEmpty("(none)")));
            yield return WaitFor(() => MessagesSince(mark).Contains("Server shutting down now. The world is saved. Until next time!"), 100f);
            if (waitOk) yield return Shot("shutting-down-now", keepHud: true);
            Check(waitOk, "\"shutting down now\" reaches this player", string.Join(" | ", MessagesSince(mark).DefaultIfEmpty("(none)")));
            yield return WaitFor(() => !Connected, 60f);
            Check(waitOk, "then the server goes", waitOk ? "disconnected" : "still connected 60 s later");
            File.WriteAllText(Path.Combine(Out, "restart-seen.txt"), DateTime.UtcNow.ToString("o", IC));
        }

        IEnumerator ClientMain()
        {
            yield return RunPhase("J", "join the dedicated server running RebootyMcRealmface", Join);
            if (!inWorld) yield break;
            var phases = new (string, string, Func<IEnumerator>)[]
            {
                ("P", "the status lists this player, with name and platform", PhaseP),
                ("H", "a due restart waits while a player is on", PhaseH),
                ("W", "a requested restart is planned and this player is warned with the time really left", PhaseW),
                ("C", "restart-cancel.txt calls the plan off", PhaseC),
                ("R", "the one-minute warning, \"restarting now\", then the server goes", PhaseR),
            };
            if (Environment.GetEnvironmentVariable("RB_END") == "shutdown")
                phases = new (string, string, Func<IEnumerator>)[]
                {
                    phases[0],
                    ("S", "a requested shutdown is planned, this player is warned, and it can be called off", PhaseS),
                    ("Z", "the one-minute warning, \"shutting down now\", then the server goes", PhaseZ),
                };
            foreach (var (name, title, body) in phases)
            {
                if (finished) yield break;
                if (!Connected && name != "R" && name != "Z") { phase = name; Result("SKIP", title, "not connected to the server any more"); continue; }
                yield return RunPhase(name, title, body);
            }
        }
    }
}
