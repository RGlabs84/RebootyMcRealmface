# Changelog

## [0.2.1] - Off Until You Say So

### Changed
- **The Watchy McRealmface widget in this package no longer starts with Windows by itself.** Its installer leaves that off; turn it on from the
  widget's right-click menu if you want it. Updating keeps the choice you already have. The package carries Watchy McRealmface 1.3.2.
- The server mod works exactly as in 0.2.0.

### Fixed
- **The widget closes properly** when it started in the tray and its window was never opened. It used to crash on Exit.

## [0.2.0] - Run It From Your Desktop

### Added
- **Shut the server down on request.** `shutdown-request.txt` works like `restart-request.txt` (minutes of warning, or 0 for now): players
  are warned, the world is saved, and the server ends with exit code 0, which most hosts leave down. The mod cannot start a stopped
  server again. A request left over from before a start is thrown away, so it can never take a server down as it comes up.
  `restart-cancel.txt` calls off a shutdown too. `ShutdownRequestEnabled` turns it off.
- **Change the settings from Watchy McRealmface.** The widget drops `settings-request.txt`; the server checks every value against its own
  range and takes all of them or none. `status.json` now carries the settings in force and the answer to the last request, so the
  widget shows what the server has. `ExitCode`, the request switches, the names and the texts cannot be changed this way.
  `SettingsRequestEnabled` turns it off.
- **A Discord webhook for each server** (`DiscordWebhookUrl`): planned restarts and shutdowns in every reader's own clock, when they happen,
  when one is called off, when the server is up, and changed settings if you want them. In the language of `WarningLanguage`.
  No post can ping anybody. The address is a secret: it stays in the server's config, and is never synced, logged or in the status file.
- Steam server rule `rb_sd`: 1 when the planned stop is a shutdown.

### Changed
- The shutdown warnings and the Discord posts exist in all ten languages; the nine beside English are machine translations until a
  native speaker corrects them.
- A new icon, in the family look of the other Mc mods.

## [0.1.0] - The First Release

### Added
- **A configurable restarter for a dedicated server.** A restart is due after `MaxUptimeHours` up (default 12), or once the
  server uses `MaxMemoryGB` (off by default) after `MemoryMinUptimeHours`. With `OnlyWhenEmpty` on (the default) it waits until
  nobody has been on for `EmptyMinutes` (30); `MaxWaitHours` ends the wait. `DailyTimes` adds fixed restarts at set times of day.
  Off until `RestarterEnabled` is turned on.
- **Restart on request.** Put `restart-request.txt` in `BepInEx/config/RebootyMcRealmface` (by FTP, on a rented host), holding
  the minutes of warning, or 0 for now; `restart-cancel.txt` calls a planned restart off. Works with the restarter off.
- **Warnings and a clean stop.** Players on the server are warned at each of `WarnMinutes` (10, 5, 1) in the centre of the
  screen. The world is saved, then the server quits with `ExitCode` (default 1) for the host to start it again.
- **Ten languages.** The warnings exist in English, German, French, Spanish, Portuguese (Brazil), Russian, Polish, Chinese
  (Simplified), Korean and Japanese; the admin picks one with `WarningLanguage`. The nine beside English are machine
  translations until a native speaker corrects them. Each message can be replaced with the admin's own words.
- **A status file for the Watchy McRealmface widget.** `BepInEx/config/RebootyMcRealmface/status.json`, every
  `StatusIntervalSeconds` (15): uptime, memory now and at its peak, who is online with their platform, and what the restarter is
  doing. The widget reads it over FTP; a copy of the widget ships in this package (`WatchyMcRealmface/`), its exe Microsoft Azure signed
  (Microsoft Azure Trusted Signing).
- **Steam server rules** `rb_up`, `rb_mem`, `rb_n`, `rb_rs` and `rb_v` (never names), for a query-port reader.
