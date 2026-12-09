<!-- CHECKPOINT -->
**Updated:** 2026-12-09. **0.2.0 RELEASED** on Thunderstore, Hexium and GitHub (tag v0.2.0; zip sha256 4f6ed72a8d90, DLL 15e3714d7f22), carrying the
signed Watchy McRealmface 1.3.0 (its tag v1.3.0, zip sha256 8378a5e28d37). Never rebuild or re-upload it.
**What 0.2.0 added:** `shutdown-request.txt` (code 0, stays down), `settings-request.txt` (Adjust.cs: all or none, answers in status.json), a Discord
webhook per server (Discord.cs; secret: never synced, logged or in the status), Steam rule `rb_sd`, a new icon (art/icon/PICKS.md).
**Gate (SSRG v1.3) on DLL 15e3714d7f22:** build 0/0; refcheck client + server OK; words 582 of 582; smoke 20 of 20; scenarios 48 of 49 (the 49th,
a2s on a -public 0 server, cannot be answered and is opt-in); client runs 30 of 30 and 32 of 32; upgrade from 0.1.0 6 of 6; design check 28 of 28;
manifest 5 of 5; badges 26 of 26; pictures live 6 of 6. Served: Thunderstore 8 of 8, GitHub same zip, Hexium 7 of 8 (manifest rewritten).
**Real Discord:** test posts sent from Watchy arrived (owner, 2026-12-09). **Not tested:** a rented host leaving a server down after a shutdown; the Manage window clicked through by hand.
**Next step:** none planned. Ideas wait in the Watchy repository's TODO.md.
**Blocked on:** nothing.
**Repo:** public main is clean (older history on the local-only branch private-history: never push it). This file is public: no server
names, machines or paths in it. `Restarter.cs` still has a comment that names a machine: reword it with the next code change (it changes the DLL hash).
**Open questions for the owner:** none.
<!-- /CHECKPOINT -->

# Gates so far, all on DLL 20785446a13d (the packaged one), 2026-12-08

Run under SSRG v1.2. Since then the gate is SSRG v1.3 (libs-Tools\SSRG-v1.3.md): v1.2 plus step 9 not applicable for a server-only mod,
the owner's ruling made on this mod. Nothing else changed, so these results stand under v1.3.

| Gate | Result | Where |
|---|---|---|
| 1 Build | PASS: 0 warnings, 0 errors | tools/gate/chain-dll-20785446a13d.txt |
| 2 Reference check, server and client | PASS: 1,109 references, 12 Harmony targets, both OK | same |
| 2b 9L words | PASS: 0 failed of 131 | tools/gate/step2b-words-dll-20785446a13d.txt |
| 3 Server smoke | PASS: 0 failed of 20 (German warnings when set) | tools/gate/step3-smoke-dll-20785446a13d.txt |
| 3b Server scenarios | 16 of 17 PASS: uptime, memory, empty wait, daily time, guard; the private (-public 0) server answers no Steam query | tools/gate/step3b-scenarios-dll-20785446a13d.txt |
| 3c Public, crossplay, FTP | PASS: 9 of 9. A -public 1 server carries all 5 rb_* rules and the widget reads them; a crossplay server writes the status and restarts on request but answers no Steam query; the widget reads the status and sends a restart over FTP (a throwaway local FTP server, plain FTP) | tools/gate/step3c-public-crossplay-ftp-dll-20785446a13d.txt |
| 4 Client test (real client joins) | PASS: 32 of 32: player listed (name, PC), a due restart waits with a player on, a 2-minute request warns "in 2 minutes", cancel, 1-minute warning, "restarting now", save, exit 3; registry and real game data untouched | tools/gate/step4-client-dll-20785446a13d.txt |
| 5 Design check | 17 claims: 17 pass, 0 broken, 0 missing, 0 not assessed | DESIGN-CHECK.tsv |
| 5b Authority and sync | PASS: no RPC registered; one vanilla message RPC sent from the server; settings synced and locked | |
| 6 Leftovers | PASS: none | |
| 7 Credits | PASS: ServerSync by blaxxun | |
| 7b Manifest | machine parts PASS; Hexium's BepInExPack pin NOT ASSESSED (not in Hexium's list); text and website a person's read | |
| 8 Fold | PASS: README v4 with the server-only waiver (the owner's call), 24 badges, PDB matches, the zip's DLL is the tested one | HexiumDist/RebootyMcRealmface-v0.1.0.zip |
| 9 Clean install from the zip | not applicable: owner's ruling, 2026-12-08: "Would never be installed via mod manager, as no mod managers manage a server... and its a server-only mod". The zip's DLL is byte-identical to the one every server test ran (20785446a13d) | |
| 10 Old saves | not applicable: first release | |
| 11 Two-player | covered by step 4 for what a second party sees (the warnings); two real clients at once is not shown | |

Bug found by the client test's design (fixed in 20785446a13d): a restart asked 2 minutes out said "in 5 minutes" (the warning mark,
not the time left).

# Studio rules

- **Server authoritative:** by construction. There is no client part; nothing a client sends is read. Restarts are asked for only by a file in the server's own config folder (an admin with the host's FTP login).
- **ServerSync:** linked from `libs-Tools/ServerSync.cs` (no private copy); every setting is server-owned and locked; `ModRequired = false` so vanilla and other clients are never turned away.
- **9L:** the in-game words exist in English plus the nine (German, French, Spanish, Portuguese_Brazilian, Russian, Polish, Chinese, Korean, Japanese), machine translations labelled as such. A server cannot learn each player's language, so the admin picks one (owner, 2026-12-08: "Server language setting"); each message can be overridden in the config.
- **Menus v2:** not applicable: the mod has no window (no GUI.Window).
- **README:** schema v4 with the server-only `no_visuals` waiver, still to write (next step).
