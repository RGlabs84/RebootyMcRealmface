# Changelog

## 0.1.0

The first release.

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
