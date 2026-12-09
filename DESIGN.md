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
6. (0.2.0) The status says what may be asked of the server, the settings in force, and what became of the last settings request.
7. (0.2.0) The widget reads the same file, and leaves the same request files, in a folder on the admin's own network: "should be able to
   read the mods over lan, gotta think like most server admins" (owner, 2026-12-09).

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
9. (0.2.0) A `shutdown-request.txt` does the same as a restart request, but the server ends with exit code 0 and stays down:
   "there needs to def be a reboot now or shutdown button with a are you sure?" (owner, 2026-12-09). The question is the widget's.
10. (0.2.0) A shutdown request left over from before the start is thrown away.
11. (0.2.0) A request is acted on only once its file has arrived whole.

## 3b. Settings on request (0.2.0)

"you should be able to adjust all this stuff. Per server, per realm. From watchy" (owner, 2026-12-09).

1. A `settings-request.txt` changes the restarter's and Discord's settings; the server checks every value against its own range.
2. It takes all of a request or none of it, saves the config, and never undoes a hand edit made at the same moment.
3. `ExitCode`, the request switches, the names and the texts cannot be changed this way.

## 3c. Discord (0.2.0)

"also add discord webhook soppurt per realm" (owner, 2026-12-09).

1. Each server posts to its own webhook: planned restarts and shutdowns, when they happen, when one is called off, and when it is up.
2. No post can ping anybody.
3. The webhook's address is never synced, logged or written to the status file, and only a Discord webhook address is accepted.

## 4. Words

The warnings exist in English and the studio's nine languages. "Server language setting" (owner, 2026-12-08): the admin picks
the language with `WarningLanguage`; each message can be replaced in the config.

## 5. Not in this version

- Starting a server that is down: the mod is not running then.
- A player's own language per player: a server cannot learn it.
- Restarting through a host's RCON: open until the owner knows how G-Portal restarts a server.
