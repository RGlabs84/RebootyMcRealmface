using BepInEx.Configuration;
using ServerSync;

namespace RebootyMcRealmface
{
    /// <summary>
    /// Every setting is server-owned (bound and added to ServerSync, locked by ServerConfigLocked; the Discord ones are local to the
    /// server and not synced at all, because the webhook is a secret), because every one of them
    /// changes what the server does to the world and to its players. Names stay English (9L trap 6).
    /// </summary>
    internal static class Settings
    {
        internal static ConfigEntry<bool> Locked = null!;

        internal static ConfigEntry<string> ServerName = null!;
        internal static ConfigEntry<bool> StatusFileEnabled = null!;
        internal static ConfigEntry<int> StatusIntervalSeconds = null!;
        internal static ConfigEntry<bool> StatusIncludeNames = null!;
        internal static ConfigEntry<bool> SteamRulesEnabled = null!;

        internal static ConfigEntry<bool> RestarterEnabled = null!;
        internal static ConfigEntry<float> MaxUptimeHours = null!;
        internal static ConfigEntry<float> MaxMemoryGB = null!;
        internal static ConfigEntry<float> MemoryMinUptimeHours = null!;
        internal static ConfigEntry<bool> OnlyWhenEmpty = null!;
        internal static ConfigEntry<int> EmptyMinutes = null!;
        internal static ConfigEntry<float> MaxWaitHours = null!;
        internal static ConfigEntry<string> DailyTimes = null!;
        internal static ConfigEntry<string> WarnMinutes = null!;
        internal static ConfigEntry<float> MinUptimeMinutes = null!;
        internal static ConfigEntry<bool> RequestFileEnabled = null!;
        internal static ConfigEntry<int> ExitCode = null!;
        internal static ConfigEntry<bool> ShutdownRequestEnabled = null!;
        internal static ConfigEntry<bool> SettingsRequestEnabled = null!;

        internal static ConfigEntry<string> DiscordWebhookUrl = null!;
        internal static ConfigEntry<bool> DiscordStops = null!;
        internal static ConfigEntry<bool> DiscordOnline = null!;
        internal static ConfigEntry<bool> DiscordSettings = null!;

        internal static ConfigEntry<Words.Language> WarningLanguage = null!;
        internal static ConfigEntry<string> TextWarnMinutes = null!;
        internal static ConfigEntry<string> TextWarnOneMinute = null!;
        internal static ConfigEntry<string> TextRestartingNow = null!;

        internal static void Bind(ConfigFile cfg, ConfigSync sync)
        {
            Locked = cfg.Bind("1 - General", "ServerConfigLocked", true, "When on, only the server's own config counts (always the case for this server-only mod).");
            sync.AddLockingConfigEntry(Locked);
            ServerName = S(cfg, sync, "1 - General", "ServerName", "", "Name shown in Watchy McRealmface. Empty: the world's name.");

            StatusFileEnabled = S(cfg, sync, "2 - Status", "StatusFileEnabled", true,
                "Write BepInEx/config/RebootyMcRealmface/status.json for the Watchy McRealmface widget (read over FTP or SFTP).");
            StatusIntervalSeconds = cfg.Bind("2 - Status", "StatusIntervalSeconds", 15,
                new ConfigDescription("Seconds between status updates.", new AcceptableValueRange<int>(5, 300)));
            sync.AddConfigEntry(StatusIntervalSeconds);
            StatusIncludeNames = S(cfg, sync, "2 - Status", "StatusIncludeNames", true,
                "List who is online (name and platform) in status.json. The file is only reachable by whoever has the host's FTP login.");
            SteamRulesEnabled = S(cfg, sync, "2 - Status", "SteamRulesEnabled", true,
                "Publish uptime, memory, player count and the next restart as Steam server rules (A2S_RULES; never names: anyone can read them).");

            RestarterEnabled = S(cfg, sync, "3 - Restarter", "RestarterEnabled", false, "Restart the server by the rules below. Off: status only.");
            MaxUptimeHours = F(cfg, sync, "3 - Restarter", "MaxUptimeHours", 12f, "A restart is due after this many hours up. 0: never for uptime.", 0f, 720f);
            MaxMemoryGB = F(cfg, sync, "3 - Restarter", "MaxMemoryGB", 0f, "A restart is due once the server uses this much memory (GB). 0: never for memory.", 0f, 256f);
            MemoryMinUptimeHours = F(cfg, sync, "3 - Restarter", "MemoryMinUptimeHours", 2f, "The memory rule waits until the server has been up this long.", 0f, 720f);
            OnlyWhenEmpty = S(cfg, sync, "3 - Restarter", "OnlyWhenEmpty", true,
                "A due restart waits until nobody is online. Off: it is announced and done with players on, after the warnings.");
            EmptyMinutes = cfg.Bind("3 - Restarter", "EmptyMinutes", 30,
                new ConfigDescription("How long the server must be empty before a due restart.", new AcceptableValueRange<int>(0, 1440)));
            sync.AddConfigEntry(EmptyMinutes);
            MaxWaitHours = F(cfg, sync, "3 - Restarter", "MaxWaitHours", 0f,
                "If a due restart has waited this long for an empty server, it is announced and done anyway. 0: wait for ever.", 0f, 168f);
            DailyTimes = S(cfg, sync, "3 - Restarter", "DailyTimes", "",
                "Fixed restarts every day, server local time, comma separated, e.g. 04:00,16:00. Done with players on, after the warnings.");
            WarnMinutes = S(cfg, sync, "3 - Restarter", "WarnMinutes", "10,5,1", "Minutes before a restart with players on at which everyone is warned.");
            MinUptimeMinutes = F(cfg, sync, "3 - Restarter", "MinUptimeMinutes", 15f, "Never restart a server that has been up for less than this.", 0f, 1440f);
            RequestFileEnabled = S(cfg, sync, "3 - Restarter", "RequestFileEnabled", true,
                "Restart on request: put a file named restart-request.txt in BepInEx/config/RebootyMcRealmface (by FTP), holding the minutes of warning (empty: the longest WarnMinutes; 0: now). Works even with RestarterEnabled off.");
            ExitCode = cfg.Bind("3 - Restarter", "ExitCode", 1,
                new ConfigDescription("The process exit code after the save. Most hosts bring a server back after a stop that is not 0; set 0 if yours restarts on any exit.",
                    new AcceptableValueRange<int>(0, 255)));
            sync.AddConfigEntry(ExitCode);
            ShutdownRequestEnabled = S(cfg, sync, "3 - Restarter", "ShutdownRequestEnabled", true,
                "Shut down on request: a file named shutdown-request.txt, like restart-request.txt. The server then ends with exit code 0, which most hosts leave down (a host that restarts on any exit brings it back). The mod cannot start a stopped server. Needs RequestFileEnabled.");
            SettingsRequestEnabled = S(cfg, sync, "3 - Restarter", "SettingsRequestEnabled", true,
                "Let Watchy McRealmface change the restarter's and Discord's settings through a file named settings-request.txt in the same folder. Every value is checked against its range here. Needs RequestFileEnabled.");

            WarningLanguage = cfg.Bind("4 - Messages", "WarningLanguage", Words.Language.English,
                "Language of the in-game restart warnings. The server cannot know each player's language, so the admin picks one.");
            sync.AddConfigEntry(WarningLanguage);
            TextWarnMinutes = S(cfg, sync, "4 - Messages", "TextWarnMinutes", "", "Your own words for the warning, {0} = minutes. Empty: the built-in text in WarningLanguage.");
            TextWarnOneMinute = S(cfg, sync, "4 - Messages", "TextWarnOneMinute", "", "Your own words for the last-minute warning. Empty: built-in.");
            TextRestartingNow = S(cfg, sync, "4 - Messages", "TextRestartingNow", "", "Your own words for the moment of the restart. Empty: built-in.");

            // never added to ServerSync: ServerSync sends its entries to every client that carries it, and a webhook address is a secret
            DiscordWebhookUrl = cfg.Bind("5 - Discord", "DiscordWebhookUrl", "",
                "This server's Discord webhook address. A secret: it stays in this file, and is never synced, logged or shown in status.json. Empty: no posts.");
            DiscordStops = cfg.Bind("5 - Discord", "DiscordStops", true, "Post planned restarts and shutdowns, when they happen, and when one is called off.");
            DiscordOnline = cfg.Bind("5 - Discord", "DiscordOnline", true, "Post when the server is up. Turn it off if another mod already says so.");
            DiscordSettings = cfg.Bind("5 - Discord", "DiscordSettings", false, "Post when a setting is changed from outside (Watchy McRealmface): which one, from what to what.");
        }

        private static ConfigEntry<T> S<T>(ConfigFile cfg, ConfigSync sync, string section, string key, T def, string desc)
        {
            var e = cfg.Bind(section, key, def, desc);
            sync.AddConfigEntry(e);
            return e;
        }

        private static ConfigEntry<float> F(ConfigFile cfg, ConfigSync sync, string section, string key, float def, string desc, float min, float max)
        {
            var e = cfg.Bind(section, key, def, new ConfigDescription(desc, new AcceptableValueRange<float>(min, max)));
            sync.AddConfigEntry(e);
            return e;
        }
    }
}
