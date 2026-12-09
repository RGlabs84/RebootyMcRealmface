# RebootyMcRealmface: design

Written 2026-12-08 from the owner's requests in the Watchy McRealmface session, quoted where they set a rule. The release gate's
design check (`DESIGN-CHECK.tsv`) checks this document claim by claim.

## 1. What it is for

"also need option of optional mod for the same outputs say if a server isnt locally hosted, server on say gportal can run the mod
which would connect to the app" (owner, 2026-12-08). The owner chose the transport: "first and last options", the status file read
over FTP and Steam server rules; and a full studio mod ("Full studio mod").

A server-only BepInEx mod. It does nothing on a client or a hosted (non-dedicated) game.

## 2. Status for Watchy McRealmface

1. It writes `BepInEx/config/RebootyMcRealmface/status.json` every `StatusIntervalSeconds` (default 15), in the shape the widget
   already reads, written so a reader never sees half a file.
2. The status carries the server's uptime, its memory now and its peak memory, and the restarter's verdict.
3. The status lists who is online, with name and platform, unless `StatusIncludeNames` is off.
4. The widget reads the file over FTP or FTPS with the host's own login, and can ask for a restart by putting a file beside it.
5. It publishes uptime, memory, player count and the next restart as Steam server rules (A2S_RULES), never names.

## 3. The restarter

"mod the would also need the ability to restart the server, take different timing and ram ram argus(ie configable restarter)"
(owner, 2026-12-08).

1. A restart is due after `MaxUptimeHours` up, or once memory reaches `MaxMemoryGB` (after `MemoryMinUptimeHours`).
2. With `OnlyWhenEmpty` on, a due restart waits until nobody has been online for `EmptyMinutes`; `MaxWaitHours` ends the wait.
3. `DailyTimes` restarts at fixed times of day, with players on, after the warnings.
4. A `restart-request.txt` in the mod's config folder restarts the server after the minutes it holds (0: now); `restart-cancel.txt`
   calls a planned restart off.
5. Players on the server are warned at each of `WarnMinutes` before a restart.
6. The world is saved before the server quits.
7. It quits with `ExitCode` (default 1), so the host brings it back. How G-Portal does that is the owner's open question.
8. Nothing is restarted in the first `MinUptimeMinutes`, except on request.

## 4. Words

The warnings exist in English and the studio's nine languages. "Server language setting" (owner, 2026-12-08): the admin picks
the language with `WarningLanguage`; each message can be replaced in the config.

## 5. Not in this version

- A player's own language per player: a server cannot learn it.
- Restarting through a host's RCON: open until the owner knows how G-Portal restarts a server.
