using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BepInEx.Configuration;

namespace RebootyMcRealmface
{
    /// <summary>
    /// Settings changed on request (owner, 2026-12-09: "you should be able to adjust all this stuff. Per server, per realm. From watchy").
    /// Watchy McRealmface drops settings-request.txt in the mod's folder; the MOD decides: only the dials below, each value checked
    /// against the setting's own range, and all of them or none. status.json then carries every dial with its value in force and the
    /// result of the last request, so the widget shows what the server has, never what it only sent.
    ///
    /// The file, one per line:  id = anything (given back in the result)   Key = value   test-discord = true   # a comment
    /// Not changeable from outside, on purpose: ExitCode (a wrong one leaves the server down after a restart), the request switches
    /// themselves, the names and the texts. A webhook goes in but never comes back out: it reads "set" or "".
    /// </summary>
    internal static class Adjust
    {
        internal const string RequestFile = "settings-request.txt";
        internal const int MaxChars = 4096;

        internal sealed class Dial
        {
            internal ConfigEntryBase Entry = null!;
            internal Func<string, string?>? Check;   // for text: null when good, else why not
            internal bool Secret;
            internal string Key => Entry.Definition.Key;
            internal string Type => Secret ? "secret" : Entry.SettingType == typeof(bool) ? "switch" : Entry.SettingType == typeof(int) ? "whole" : Entry.SettingType == typeof(float) ? "number" : "text";
            internal string Shown => Secret ? (string.IsNullOrWhiteSpace((string)Entry.BoxedValue) ? "" : "set") : Text(Entry.BoxedValue);
            internal double? Min => Entry.Description.AcceptableValues is AcceptableValueRange<float> f ? f.MinValue : Entry.Description.AcceptableValues is AcceptableValueRange<int> i ? i.MinValue : (double?)null;
            internal double? Max => Entry.Description.AcceptableValues is AcceptableValueRange<float> f ? f.MaxValue : Entry.Description.AcceptableValues is AcceptableValueRange<int> i ? i.MaxValue : (double?)null;
        }

        internal sealed class Result
        {
            internal DateTime AtUtc;
            internal string Id = "";
            internal bool Ok;
            internal readonly List<string> Changed = new List<string>(), Refused = new List<string>();
        }

        internal static Result? Last { get; private set; }

        private static List<Dial>? _dials;

        internal static IReadOnlyList<Dial> Dials => _dials ??= new List<Dial>
        {
            new Dial { Entry = Settings.RestarterEnabled },
            new Dial { Entry = Settings.MaxUptimeHours },
            new Dial { Entry = Settings.MaxMemoryGB },
            new Dial { Entry = Settings.MemoryMinUptimeHours },
            new Dial { Entry = Settings.OnlyWhenEmpty },
            new Dial { Entry = Settings.EmptyMinutes },
            new Dial { Entry = Settings.MaxWaitHours },
            new Dial { Entry = Settings.DailyTimes, Check = DailyTimesOk },
            new Dial { Entry = Settings.WarnMinutes, Check = WarnMinutesOk },
            new Dial { Entry = Settings.MinUptimeMinutes },
            new Dial { Entry = Settings.DiscordWebhookUrl, Secret = true, Check = v => v.Length == 0 || Discord.UrlOk(v) ? null : "not a Discord webhook address" },
            new Dial { Entry = Settings.DiscordStops },
            new Dial { Entry = Settings.DiscordOnline },
            new Dial { Entry = Settings.DiscordSettings },
        };

        internal static void Apply(string body, DateTime now)
        {
            var r = new Result { AtUtc = now };
            var todo = new List<KeyValuePair<Dial, object>>();
            bool test = false;
            if (body.Length > MaxChars)
            {
                r.Refused.Add($"the request is longer than {MaxChars} characters");
            }
            else
            {
                foreach (string raw in body.Split('\n'))
                {
                    string line = raw.Trim().TrimStart('﻿');
                    if (line.Length == 0 || line[0] == '#') continue;
                    int eq = line.IndexOf('=');
                    string key = eq > 0 ? line.Substring(0, eq).Trim() : line, value = eq > 0 ? line.Substring(eq + 1).Trim() : "";
                    if (eq <= 0) { r.Refused.Add($"{Safe(key)}: not 'Key = value'"); continue; }
                    if (key == "id") { r.Id = Safe(value); continue; }
                    if (key == "test-discord") { test = value == "true"; continue; }
                    Dial? d = Dials.FirstOrDefault(x => x.Key == key);
                    if (d == null) { r.Refused.Add($"{Safe(key)}: not a setting that can be changed from outside"); continue; }
                    if (todo.Any(t => t.Key == d)) { r.Refused.Add($"{key}: given twice"); continue; }
                    string? why = Read(d, value, out object parsed);
                    if (why != null) r.Refused.Add($"{key}: {why}"); else todo.Add(new KeyValuePair<Dial, object>(d, parsed));
                }
            }
            if (todo.Count == 0 && !test && r.Refused.Count == 0) r.Refused.Add("the request holds no setting");

            if (r.Refused.Count == 0)
            {
                foreach (var t in todo)
                {
                    string before = t.Key.Shown;
                    if (Equals(t.Key.Entry.BoxedValue, t.Value)) continue;
                    t.Key.Entry.BoxedValue = t.Value;
                    r.Changed.Add(t.Key.Secret ? $"{t.Key.Key}: {(t.Key.Shown.Length > 0 ? "set" : "cleared")}" : $"{t.Key.Key}: {Or(before)} -> {Or(t.Key.Shown)}");
                }
            }
            r.Ok = r.Refused.Count == 0;
            Last = r;
            Plugin.Log.LogInfo(r.Ok
                ? $"[Settings] request {r.Id}: {(r.Changed.Count > 0 ? string.Join("; ", r.Changed) : "nothing to change")}"
                : $"[Settings] request {r.Id} refused, nothing changed: {string.Join("; ", r.Refused)}");
            if (r.Ok && r.Changed.Count > 0 && Settings.DiscordSettings.Value)
            {
                Discord.Say(Words.Post.SettingsChanged, "", string.Join("\n", r.Changed.Select(c => "`" + c.Replace('`', '\'') + "`")));
            }
            if (r.Ok && test) Discord.Say(Words.Post.Test);
        }

        private static string? Read(Dial d, string value, out object parsed)
        {
            parsed = "";
            if (d.Entry.SettingType == typeof(bool))
            {
                if (value != "true" && value != "false") return "true or false";
                parsed = value == "true";
                return null;
            }
            if (d.Entry.SettingType == typeof(int))
            {
                if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int i)) return "a whole number";
                if (i < d.Min || i > d.Max) return $"from {Text(d.Min!)} to {Text(d.Max!)}";
                parsed = i;
                return null;
            }
            if (d.Entry.SettingType == typeof(float))
            {
                if (!float.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out float f) || float.IsNaN(f) || float.IsInfinity(f)) return "a number";
                if (f < d.Min || f > d.Max) return $"from {Text(d.Min!)} to {Text(d.Max!)}";
                parsed = f;
                return null;
            }
            parsed = value;
            return d.Check?.Invoke(value);
        }

        private static string? DailyTimesOk(string v)
        {
            if (v.Length == 0) return null;
            string[] parts = v.Split(',');
            if (parts.Length > 24) return "24 times at most";
            return parts.All(p => TimeSpan.TryParseExact(p.Trim(), new[] { @"h\:mm", @"hh\:mm" }, CultureInfo.InvariantCulture, out TimeSpan t) && t < TimeSpan.FromDays(1))
                ? null : "times like 04:00,16:00, or empty";
        }

        private static string? WarnMinutesOk(string v)
        {
            string[] parts = v.Split(',');
            if (parts.Length > 12) return "12 warnings at most";
            return parts.All(p => int.TryParse(p.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int m) && m >= 1 && m <= 240)
                ? null : "minutes from 1 to 240 like 10,5,1";
        }

        internal static string Text(object v) => v switch
        {
            bool b => b ? "true" : "false",
            float f => f.ToString("0.###", CultureInfo.InvariantCulture),
            double f => f.ToString("0.###", CultureInfo.InvariantCulture),
            IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
            _ => v?.ToString() ?? "",
        };

        private static string Or(string s) => s.Length > 0 ? s : "(empty)";

        // what came from the file is repeated only as plain, short text
        private static string Safe(string s)
        {
            var b = new StringBuilder();
            foreach (char c in s)
            {
                if (b.Length >= 40) break;
                if (char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == ' ') b.Append(c);
            }
            return b.ToString();
        }
    }
}
