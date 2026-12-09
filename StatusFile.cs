using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace RebootyMcRealmface
{
    /// <summary>One moment of the server, shared by the status file and the Steam rules.</summary>
    internal sealed class Snapshot
    {
        internal DateTime AtUtc;
        internal string Name = "", Verdict = "";
        internal bool Going;
        internal double UpH, MemGB, PeakGB;
        internal List<Person> People = new List<Person>();
        internal int? RestartInMin;

        internal static Snapshot Take(Restarter r, DateTime nowUtc)
        {
            string name = Settings.ServerName.Value;
            if (string.IsNullOrWhiteSpace(name)) name = ZNet.instance != null ? ZNet.instance.GetWorldName() : "Valheim";
            return new Snapshot
            {
                AtUtc = nowUtc, Name = name, Verdict = r.Verdict, Going = r.Going,
                UpH = Machine.UptimeHours(nowUtc), MemGB = Machine.MemoryGB(), PeakGB = Machine.PeakMemoryGB(), People = Roster.Now(), RestartInMin = r.MinutesLeft(nowUtc),
            };
        }
    }

    /// <summary>
    /// BepInEx/config/RebootyMcRealmface/status.json, in the shape Watchy McRealmface already reads from its SSH feed (one realm):
    /// {"schema":1,"at","beatSec","source","version","watcherAgeSec","limits":{"upH","memGB","idleMin"},"servers":[{"name",
    /// "state","verdict","upH","memGB","players","countAgeMin","who":[{"name","platform"}],"restartInMin"}]}.
    /// Written temp-then-rename (Wonderland's BarrkBotStats.WriteAtomic), so a reader never sees half a file. Never in a world
    /// folder (libs-Tools VALHEIM-1.0-SAVE-SYSTEM-FACTS.md, the naming traps).
    /// </summary>
    internal static class StatusFile
    {
        internal static string PathNow => Path.Combine(Plugin.Folder, "status.json");

        internal static void Write(Snapshot s)
        {
            var j = new StringBuilder(512);
            j.Append("{\"schema\":1,\"at\":").Append(Q(s.AtUtc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)))
             .Append(",\"beatSec\":").Append(Settings.StatusIntervalSeconds.Value)
             .Append(",\"source\":").Append(Q(Plugin.ModName)).Append(",\"version\":").Append(Q(Plugin.ModVersion))
             .Append(",\"watcherAgeSec\":0,\"limits\":{");
            var limits = new List<string>();
            if (Settings.RestarterEnabled.Value && Settings.MaxUptimeHours.Value > 0) limits.Add("\"upH\":" + N(Settings.MaxUptimeHours.Value));
            if (Settings.RestarterEnabled.Value && Settings.MaxMemoryGB.Value > 0) limits.Add("\"memGB\":" + N(Settings.MaxMemoryGB.Value));
            if (Settings.RestarterEnabled.Value && Settings.OnlyWhenEmpty.Value) limits.Add("\"idleMin\":" + Settings.EmptyMinutes.Value);
            j.Append(string.Join(",", limits)).Append("},\"servers\":[{\"name\":").Append(Q(s.Name))
             .Append(",\"state\":").Append(Q(s.Going ? "deactivating" : "active"))
             .Append(",\"verdict\":").Append(Q(s.Verdict))
             .Append(",\"upH\":").Append(N(s.UpH));
            if (s.MemGB >= 0) j.Append(",\"memGB\":").Append(N(s.MemGB));
            if (s.PeakGB >= 0) j.Append(",\"memPeakGB\":").Append(N(s.PeakGB));
            j.Append(",\"players\":").Append(s.People.Count).Append(",\"countAgeMin\":0");
            if (Settings.StatusIncludeNames.Value)
            {
                j.Append(",\"who\":[");
                for (int i = 0; i < s.People.Count; i++)
                {
                    if (i > 0) j.Append(',');
                    j.Append("{\"name\":").Append(Q(s.People[i].Name)).Append(",\"platform\":").Append(Q(s.People[i].Platform)).Append('}');
                }
                j.Append(']');
            }
            if (s.RestartInMin is int m) j.Append(",\"restartInMin\":").Append(m);
            j.Append("}]}");
            WriteAtomic(PathNow, j.ToString());
        }

        private static string N(double v) => Math.Round(v, 2).ToString("0.##", CultureInfo.InvariantCulture);

        private static string Q(string s)
        {
            var b = new StringBuilder(s.Length + 2).Append('"');
            foreach (char c in s ?? "")
            {
                switch (c)
                {
                    case '"': b.Append("\\\""); break;
                    case '\\': b.Append("\\\\"); break;
                    default:
                        if (c < 0x20 || c == (char)0x2028 || c == (char)0x2029) b.Append(@"\u").Append(((int)c).ToString("x4"));
                        else b.Append(c);
                        break;
                }
            }
            return b.Append('"').ToString();
        }

        private static void WriteAtomic(string path, string text)
        {
            string temp = path + ".tmp";
            File.WriteAllText(temp, text, new UTF8Encoding(false));
            try
            {
                if (File.Exists(path)) File.Replace(temp, path, null); else File.Move(temp, path);
            }
            catch (Exception)
            {
                if (File.Exists(path)) File.Delete(path);
                File.Move(temp, path);
            }
        }
    }
}
