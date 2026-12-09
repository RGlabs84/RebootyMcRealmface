using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

namespace RebootyMcRealmface
{
    /// <summary>
    /// The restarter, checked once a second on the server.
    ///   DUE      up MaxUptimeHours or more, or using MaxMemoryGB or more after MemoryMinUptimeHours.
    ///   EMPTY    nobody ready on the server; "empty for" counts wall-clock minutes.
    ///   due and empty for EmptyMinutes                    -> restart now (nobody to warn)
    ///   due with players, OnlyWhenEmpty off, or waited MaxWaitHours -> announce, warn at WarnMinutes, restart
    ///   a DailyTimes time comes within the longest warning  -> announce, warn, restart at that time
    ///   restart-request.txt appears                         -> the same, after its minutes (0: now); restart-cancel.txt calls it off
    ///   shutdown-request.txt appears                        -> the same warnings and save, but the process ends with code 0: the host
    ///                                                          leaves it down. One left over from before the start is thrown away
    ///   settings-request.txt appears                        -> Adjust checks and applies it
    /// A planned restart with nobody online is done at once. Nothing is restarted in the first MinUptimeMinutes, except on request.
    /// The restart: tell everyone, write the status ("deactivating"), wait 3 s for the message to land, save the world
    /// (ZNet.Save(true), synchronous; decompile ZNet.cs:1401-1425), then Application.Quit(ExitCode). Vanilla's quit path saves
    /// once more (Game.OnApplicationQuit -> Game.Shutdown -> ZNet.Shutdown(save)), which costs about a second.
    /// The verdict strings match the TheWall idle-restart watcher's, so Watchy McRealmface reads both the same way.
    /// </summary>
    internal sealed class Restarter
    {
        internal const string RequestFile = "restart-request.txt", CancelFile = "restart-cancel.txt", ShutdownFile = "shutdown-request.txt";

        internal string Verdict { get; private set; } = "starting";
        internal DateTime? PlannedUtc { get; private set; }
        internal bool Going { get; private set; }
        internal bool Shutdown { get; private set; }   // the planned (or running) stop is a shutdown, not a restart

        private string _reason = "";
        private DateTime? _emptySince, _dueSince;
        private bool _swept;
        private readonly HashSet<int> _warned = new HashSet<int>();
        private readonly HashSet<DateTime> _dailyDone = new HashSet<DateTime>();

        internal int? MinutesLeft(DateTime nowUtc) =>
            PlannedUtc is DateTime at ? Math.Max(0, (int)Math.Ceiling((at - nowUtc).TotalMinutes)) : (int?)null;

        internal void Tick(DateTime now)
        {
            if (Going)
            {
                return;
            }
            if (!_swept)
            {
                _swept = true;
                SweepLeftovers();
                if (Settings.DiscordOnline.Value) Discord.Say(Words.Post.Online);
            }
            int people = Roster.Now().Count;
            if (people == 0) _emptySince ??= now; else _emptySince = null;
            double up = Machine.UptimeHours(now), mem = Machine.MemoryGB();
            bool settled = up * 60 >= Settings.MinUptimeMinutes.Value;

            ReadRequests(now);
            if (Going)
            {
                return;   // a request to restart now has just been acted on: keep its verdict
            }
            if (PlannedUtc is DateTime planned)
            {
                Countdown(now, planned, people);
                return;
            }
            if (!Settings.RestarterEnabled.Value)
            {
                _dueSince = null;
                Verdict = "restarter off: status only";
                return;
            }

            int lead = Warnings().FirstOrDefault();
            if (settled && NextDaily(now) is DateTime daily && (daily - now).TotalMinutes <= lead)
            {
                _dailyDone.Add(daily);
                Plan(daily, $"daily restart at {daily.ToLocalTime():HH:mm}");
                Countdown(now, daily, people);
                return;
            }

            string? why = null;
            if (Settings.MaxUptimeHours.Value > 0 && up >= Settings.MaxUptimeHours.Value) why = $"up {up:0.0} h";
            else if (Settings.MaxMemoryGB.Value > 0 && mem >= Settings.MaxMemoryGB.Value && up >= Settings.MemoryMinUptimeHours.Value) why = $"using {mem:0.0} GB";
            if (why == null || !settled)
            {
                _dueSince = null;
                Verdict = NotDue(up, mem);
                return;
            }
            _dueSince ??= now;
            if (people == 0)
            {
                double quiet = (now - _emptySince!.Value).TotalMinutes;
                if (!Settings.OnlyWhenEmpty.Value || quiet >= Settings.EmptyMinutes.Value)
                {
                    Restart($"{why}, empty for {quiet:0} min");
                    return;
                }
                Verdict = $"due ({why}), empty for {quiet:0} of {Settings.EmptyMinutes.Value} min";
                return;
            }
            bool waited = Settings.MaxWaitHours.Value > 0 && (now - _dueSince.Value).TotalHours >= Settings.MaxWaitHours.Value;
            if (!Settings.OnlyWhenEmpty.Value || waited)
            {
                Plan(now.AddMinutes(lead), waited ? $"{why}, waited {Settings.MaxWaitHours.Value:0.#} h for an empty hall" : why);
                Countdown(now, PlannedUtc!.Value, people);
                return;
            }
            Verdict = $"due ({why}), {people} player(s) online";
        }

        private static string NotDue(double up, double mem)
        {
            var parts = new List<string>();
            parts.Add(Settings.MaxUptimeHours.Value > 0 ? $"up {up:0.0} h of {Settings.MaxUptimeHours.Value:0.#} h" : $"up {up:0.0} h");
            if (mem >= 0) parts.Add(Settings.MaxMemoryGB.Value > 0 ? $"using {mem:0.0} GB of {Settings.MaxMemoryGB.Value:0.#} GB" : $"using {mem:0.0} GB");
            return "not due: " + string.Join(", ", parts);
        }

        private void Plan(DateTime atUtc, string reason, bool shutdown = false)
        {
            PlannedUtc = atUtc;
            Shutdown = shutdown;
            _reason = reason;
            _warned.Clear();
            Plugin.Log.LogInfo($"[Restarter] {(shutdown ? "shutdown" : "restart")} planned at {atUtc.ToLocalTime():HH:mm:ss}: {reason}");
            // with nobody on it happens at once, and that is the one post worth making
            if (Settings.DiscordStops.Value && Roster.Now().Count > 0) Discord.Say(shutdown ? Words.Post.ShutdownPlanned : Words.Post.RestartPlanned, Discord.When(atUtc));
        }

        private void Countdown(DateTime now, DateTime at, int people)
        {
            double left = (at - now).TotalMinutes;
            if (people == 0 || left <= 0)
            {
                Stop(people == 0 ? $"{_reason} (nobody online)" : _reason, Shutdown);
                return;
            }
            // the closest warning not yet given; the earlier ones it passed are skipped, never fired late in a burst
            int[] marks = Warnings();
            int due = marks.Where(m => left <= m && !_warned.Contains(m)).DefaultIfEmpty(-1).Min();
            if (due > 0)
            {
                foreach (int m in marks.Where(m => m >= due)) _warned.Add(m);
                // say the time really left, never the mark: a restart asked for 2 minutes out crosses the 5-minute mark at
                // once, and "in 5 minutes" would be wrong (found while writing the client test, 2026-12-08)
                int say = Math.Min(due, Math.Max(1, (int)Math.Ceiling(left - 0.05)));
                Words.Tell(say == 1 ? Words.Get(Shutdown ? Words.Key.ShutdownOneMinute : Words.Key.WarnOneMinute)
                    : Words.Get(Shutdown ? Words.Key.ShutdownMinutes : Words.Key.WarnMinutes, say));
            }
            Verdict = $"planned {(Shutdown ? "shutdown" : "restart")} at {at.ToLocalTime():HH:mm} (in {Math.Ceiling(left):0} min): {_reason}";
        }

        /// <summary>A shutdown asked for while the server was already down must not take it down again at its next start.</summary>
        private static void SweepLeftovers()
        {
            string left = Path.Combine(Plugin.Folder, ShutdownFile);
            if (File.Exists(left) && TryTake(left, out _))
            {
                Plugin.Log.LogWarning($"[Restarter] {ShutdownFile} was there before this start: thrown away, not acted on");
            }
        }

        /// <summary>The admin's files, put in by FTP or over the network. A request is acted on only once it is deleted, so it can never loop.</summary>
        private void ReadRequests(DateTime now)
        {
            if (!Settings.RequestFileEnabled.Value)
            {
                return;
            }
            string cancel = Path.Combine(Plugin.Folder, CancelFile), request = Path.Combine(Plugin.Folder, RequestFile);
            if (File.Exists(cancel) && TryTake(cancel, out _))
            {
                if (PlannedUtc != null)
                {
                    Plugin.Log.LogInfo($"[Restarter] planned {(Shutdown ? "shutdown" : "restart")} called off by {CancelFile}");
                    if (Settings.DiscordStops.Value) Discord.Say(Words.Post.CalledOff);
                }
                PlannedUtc = null;
                Shutdown = false;
                _dueSince = now; // a due restart starts its wait over
            }
            string adjust = Path.Combine(Plugin.Folder, Adjust.RequestFile), down = Path.Combine(Plugin.Folder, ShutdownFile);
            if (Settings.SettingsRequestEnabled.Value && Arrived(adjust) && TryTake(adjust, out string wanted))
            {
                Plugin.Instance.ChangeSettings(() => Adjust.Apply(wanted, now));
                Plugin.Instance.Publish(); // the answer is in the status file at once
            }
            if (Settings.ShutdownRequestEnabled.Value && Arrived(down) && TryTake(down, out string when))
            {
                if (File.Exists(request)) TryTake(request, out _); // asked for both: the shutdown counts
                int wait = Minutes(when);
                if (wait == 0) Stop("requested by the admin", shutdown: true); else Plan(now.AddMinutes(wait), "requested by the admin", shutdown: true);
                return;
            }
            if (!Arrived(request) || !TryTake(request, out string body))
            {
                return;
            }
            int minutes = Minutes(body);
            if (minutes == 0)
            {
                Restart("requested by the admin");
                return;
            }
            Plan(now.AddMinutes(minutes), "requested by the admin");
        }

        private readonly Dictionary<string, KeyValuePair<string, int>> _arriving = new Dictionary<string, KeyValuePair<string, int>>();

        /// <summary>Is the request there, and whole? Over FTP or a network folder it can be seen while it is still being written, so it counts
        /// only once it looks the same as a second ago (an empty one, which may just not have its text yet, after five). No clock is compared:
        /// the writer's may be wrong.</summary>
        private bool Arrived(string path)
        {
            var f = new FileInfo(path);
            if (!f.Exists)
            {
                _arriving.Remove(path);
                return false;
            }
            string look = f.Length + " " + f.LastWriteTimeUtc.Ticks;
            int same = _arriving.TryGetValue(path, out var before) && before.Key == look ? before.Value + 1 : 0;
            _arriving[path] = new KeyValuePair<string, int>(look, same);
            if (same < (f.Length > 0 ? 1 : 5))
            {
                return false;
            }
            _arriving.Remove(path);
            return true;
        }

        private static int Minutes(string body) =>
            int.TryParse(body.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) ? Math.Max(0, Math.Min(m, 1440)) : Warnings().FirstOrDefault();

        private static bool TryTake(string path, out string body)
        {
            body = "";
            try
            {
                body = File.ReadAllText(path);
                File.Delete(path);
                return !File.Exists(path);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[Restarter] cannot take {Path.GetFileName(path)}: {e.Message}");
                return false;
            }
        }

        internal static int[] Warnings()
        {
            var list = new List<int>();
            foreach (string part in (Settings.WarnMinutes.Value ?? "").Split(','))
            {
                if (int.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) && m > 0 && m <= 240) list.Add(m);
            }
            return list.Distinct().OrderByDescending(m => m).ToArray();
        }

        /// <summary>The next DailyTimes moment (server local time) after now that has not been planned yet, in UTC.</summary>
        private DateTime? NextDaily(DateTime nowUtc)
        {
            DateTime local = nowUtc.ToLocalTime();
            DateTime? best = null;
            foreach (string part in (Settings.DailyTimes.Value ?? "").Split(','))
            {
                if (!TimeSpan.TryParseExact(part.Trim(), new[] { @"h\:mm", @"hh\:mm" }, CultureInfo.InvariantCulture, out TimeSpan t) || t >= TimeSpan.FromDays(1))
                {
                    continue;
                }
                for (int day = 0; day <= 1; day++)
                {
                    DateTime at = local.Date.AddDays(day).Add(t).ToUniversalTime();
                    if (at > nowUtc && !_dailyDone.Contains(at))
                    {
                        if (best == null || at < best) best = at;
                        break;
                    }
                }
            }
            return best;
        }

        internal void Restart(string reason) => Stop(reason, shutdown: false);

        private void Stop(string reason, bool shutdown)
        {
            if (Going)
            {
                return;
            }
            Going = true;
            PlannedUtc = null;
            Shutdown = shutdown;
            Verdict = $"{(shutdown ? "shutting down" : "restarting")} now: {reason}";
            Plugin.Log.LogInfo($"[Restarter] {(shutdown ? "SHUTTING DOWN" : "RESTARTING")}: {reason}");
            Words.Tell(Words.Get(shutdown ? Words.Key.ShuttingDownNow : Words.Key.RestartingNow));
            if (Settings.DiscordStops.Value) Discord.Say(shutdown ? Words.Post.ShutdownNow : Words.Post.RestartNow);
            Plugin.Instance.Publish(); // the widget sees "deactivating" before the server goes
            Plugin.Instance.StartCoroutine(SaveAndQuit(shutdown));
        }

        private static IEnumerator SaveAndQuit(bool shutdown)
        {
            yield return new WaitForSecondsRealtime(3f);
            try
            {
                if (ZNet.instance != null)
                {
                    ZNet.instance.Save(true);
                    Plugin.Log.LogInfo("[Restarter] world saved");
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[Restarter] save before quit failed ({e.Message}); vanilla's quit saves once more");
            }
            yield return new WaitForSecondsRealtime(1f);
            Discord.Flush(3000);
            int code = shutdown ? 0 : Settings.ExitCode.Value;
            Plugin.Log.LogInfo($"[Restarter] quitting with exit code {code} {(shutdown ? "for the host to leave the server down" : "for the host to start the server again")}");
            Application.Quit(code);
        }
    }
}
