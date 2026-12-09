<!-- README schema v4.1 -->
<!--
  SOURCE of the store README (README schema v4, with the server-only no_visuals waiver in screenshots/shots.json).
  Edit THIS file, then run:  python -X utf8 tools/fold.py --check-badges
  The fold forges HexiumDist/README.md from it with ../libs-Tools/readme-forge/forge_readme.py --schema 4. Never edit that output.
  Numbers that live in the code come from readme_gen.py ({{gen ...}}); every setting goes through {{key ...}}.
-->
# 🐏 RebootyMcRealmface

{{rune ᛉ | REBOOTYMCREALMFACE | THE SERVER RESTARTS ITSELF, AND SAYS SO | 16a34a}}
{{badge VERSION | {{version}} | 8b1e1e}}
{{badge SERVER ONLY | NOTHING FOR PLAYERS TO INSTALL | 1f4e79}}

| ⏱️ **Uptime** | 🧠 **Memory** | 🕓 **Daily times** | 📣 **10 languages** |
|:-:|:-:|:-:|:-:|
| restart after hours up | restart when it bloats | restart on the clock | warnings players can read |

> *"A ram does not ask the gate whether it is ready. It lowers its head, gives fair warning, and goes through."*

### A restarter for your Valheim server that warns, saves, and steps aside.

RebootyMcRealmface runs on the dedicated server only. It restarts the server when it has been up too long, when it holds too much memory, at set times of day, or when you ask, and it waits for an empty server first if you want it to.

Rented hosts such as G-Portal give you no shell, only FTP. So the mod also writes a small status file you can read over FTP, and the **Watchy McRealmface** desktop widget shows it: uptime, memory, who is on, and what the restarter is about to do.

---

{{rune ᛞ | NEW IN {{version}} | OFF UNTIL YOU SAY SO | 8b1e1e}}

**The Watchy McRealmface widget no longer starts with Windows by itself.**

| You | It |
|---|---|
| **install the widget** | leaves start with Windows off |
| **want it to start with Windows** | right-click the widget and choose Start with Windows |
| **update the widget** | keeps the choice you already have |
| **exit it from the tray** | closes cleanly, even if you never opened its window |

The server mod works exactly as in 0.2.0.

---|---|
| **press Shut down in the widget** | warns the players, saves the world, and stays down until you start it again |
| **change a rule in the widget** | checks every value itself, takes all of them or none, and reports what it has now |
| **give it a Discord webhook** ({{key DiscordWebhookUrl}}) | posts restarts, shutdowns and when it is up, in your language, without ever pinging anybody |

---

{{rune ᚾ | BEFORE YOU INSTALL | READ THIS | b8860b}}

| | If… | Then… |
|---|---|---|
| 🏰 | you run a **dedicated server** | install it there only. Players install nothing. |
| 🔁 | your host must start the server again | the mod saves and quits with {{key ExitCode}} (default 1). Most hosts bring a server back after a stop that is not 0; if yours restarts on any exit, set it to 0. **Check your host's panel once.** |
| 💤 | you only want the status file | leave {{key RestarterEnabled}} off: nothing restarts unless you drop a request file |

---

{{rune ᛇ | I | THE RESTART | 16a34a}}

**Due, then empty, then warned, then saved, then gone.**

| When | It |
|---|---|
| ⏱️ **up {{key MaxUptimeHours}} hours** | the restart is due |
| 🧠 **at {{key MaxMemoryGB}} GB of memory** after {{key MemoryMinUptimeHours}} hours | the restart is due |
| 🫥 **due, and empty for {{key EmptyMinutes}} minutes** | it restarts, with nobody to warn ({{key OnlyWhenEmpty}}) |
| 👥 **due, with players on for {{key MaxWaitHours}} hours** | it stops waiting: it warns, then restarts |
| 🕓 **a time in {{key DailyTimes}}** | it warns, then restarts at that time, players or not |
| 📄 **`restart-request.txt` appears** | it restarts after the minutes in the file (0 = now); `restart-cancel.txt` calls it off |
| 🌙 **`shutdown-request.txt` appears** | the same, but it ends with exit code 0 and stays down, unless your host restarts on any exit ({{key ShutdownRequestEnabled}}) |
| 🐣 **up less than {{key MinUptimeMinutes}} minutes** | nothing restarts, except on request |

Before it goes, the world is saved. Then the server quits with {{key ExitCode}}, and your host starts it again.

---

{{rune ᚱ | II | THE WARNINGS | 16a34a}}

**Players on the server are told at each of {{key WarnMinutes}} minutes, and once more as it goes.**

| Setting | What it does |
|---|---|
| {{key WarningLanguage}} | English, German, French, Spanish, Portuguese (Brazil), Russian, Polish, Chinese, Korean or Japanese. A server cannot tell each player's language, so you pick one. The nine beside English are machine translations for now. |
| {{key TextWarnMinutes}} · {{key TextWarnOneMinute}} · {{key TextRestartingNow}} | your own words instead, `{0}` for the minutes |

---

{{rune ᚨ | III | THE STATUS FILE | 16a34a}}

**`BepInEx/config/RebootyMcRealmface/status.json`, rewritten every {{key StatusIntervalSeconds}} seconds.**

| It holds | Notes |
|---|---|
| uptime, memory now and at its peak | measured on the server, live |
| who is online, with their platform | off with {{key StatusIncludeNames}} |
| what the restarter is doing | "not due", "due, empty for 12 of 30 min", "planned restart at 04:00" |
| the settings in force, and the answer to the last change | a webhook address is never in it: it only says "set" |

The **Watchy McRealmface** widget for Windows reads it over FTP (with your host's own login) or from a folder on your own network, and leaves the request files for you. It is in this package's `WatchyMcRealmface` folder, and on GitHub. The exe is **Microsoft Azure signed** (Microsoft Azure Trusted Signing, signer "ross gilson"). Turn the file off with {{key StatusFileEnabled}}.

**The Manage button on each card changes that realm's rules, reboots it or shuts it down.** It asks first, and your server checks every value itself:

{{shot screenshots/01-card-manage.png | One realm's card in the Watchy McRealmface app, with its Manage button | The Watchy McRealmface app: every realm's card has a Manage button.}}

{{shot screenshots/02-manage-window.png | The Manage window in the Watchy McRealmface app: restart rules, Discord webhook, Reboot now and Shut down buttons | The Watchy McRealmface app: one realm's rules, as its server reports them.}}

{{shot screenshots/03-shutdown-question.png | The Watchy McRealmface app asks before a shutdown and wants the realm's name typed | The Watchy McRealmface app: are you sure? A shutdown wants the name typed.}}

The app also gives you Windows notifications before, during and after a restart:

{{shot screenshots/04-notice-will-restart.png | Windows notification from the Watchy McRealmface app: Emberfall will restart soon, in about 4 minutes if the hall stays empty | The Watchy McRealmface app, before: a realm will restart soon.}}

{{shot screenshots/05-notice-restarting.png | Windows notification from the Watchy McRealmface app: Emberfall is restarting, the world is being saved | The Watchy McRealmface app, during: the realm is restarting.}}

{{shot screenshots/06-notice-back-up.png | Windows notification from the Watchy McRealmface app: Emberfall is back up, the restart is complete | The Watchy McRealmface app, after: the realm is back up.}}

The server also publishes uptime, memory, players and the next restart as Steam server rules (`rb_up`, `rb_mem`, `rb_n`, `rb_rs`, `rb_sd`), never names: {{key SteamRulesEnabled}}. **Steam-only servers only:** a crossplay server answers no Steam query, so there the widget reads the status file over FTP.

---

{{rune ᚹ | IV | DISCORD | 16a34a}}

**One webhook for each server, so every realm can speak in its own channel.**

| It posts | Turn it off with |
|---|---|
| a planned restart or shutdown, in each reader's own clock; when it happens; when it is called off | {{key DiscordStops}} |
| that the server is up | {{key DiscordOnline}} |
| settings changed from the widget (off unless you turn it on) | {{key DiscordSettings}} |

The address is a secret. It stays in the server's config: never synced to players, never in the log or the status file.

---

{{rune ᛃ | THE LEDGER | RESTARTER DEFAULTS | 3d3d3d}}

**What the restarter is set to out of the box.** All set on the server.

{{gen ledger}}

---

{{rune ᚠ | THE TOOLBOX | QUICK START | 1b1b1b | 8b1e1e | e8c35a}}

**First ten minutes:** drop `RebootyMcRealmface.dll` into the server's `BepInEx/plugins` → restart → open `BepInEx/config/wubarrk.rebootymcrealmface.cfg` → set {{key RestarterEnabled}} to true and your times → save (it is read live, no restart).

<details>
<summary>🛠️ <b>Restart by hand, over FTP</b></summary>

| Put this file in `BepInEx/config/RebootyMcRealmface/` | It |
|---|---|
| `restart-request.txt` holding `10` | warns for 10 minutes, then restarts |
| `restart-request.txt` holding `0` | restarts now (the world is saved first) |
| `shutdown-request.txt` holding `10` or `0` | the same, then stays down |
| `restart-cancel.txt` | calls off a planned restart or shutdown |
| `settings-request.txt` holding lines such as `MaxUptimeHours = 48` | changes those settings, all or none ({{key SettingsRequestEnabled}}) |

The mod deletes each file once it has read it ({{key RequestFileEnabled}}).

</details>

---

{{rune ᚷ | MULTIPLAYER | WHO NEEDS WHAT | 1f4e79}}

| 🌍 Works with vanilla players | 🏰 Needs it on the server | 🤝 Needs it on both ends |
|---|---|---|
| everyone: the warnings are the game's own messages | everything: it is a server-only mod | nothing |

---

{{rune ᛚ | SETTINGS | SERVER CONFIG | b8860b}}

`BepInEx/config/wubarrk.rebootymcrealmface.cfg` **on the server**, read live (checked every 5 s).

<details>
<summary>🔒 <b>Server</b>: every setting lives on the server</summary>

| Section | Settings |
|---|---|
| 1 - General | {{key ServerConfigLocked}} · {{key ServerName}} |
| 2 - Status | {{key StatusFileEnabled}} · {{key StatusIntervalSeconds}} · {{key StatusIncludeNames}} · {{key SteamRulesEnabled}} |
| 3 - Restarter | {{key RestarterEnabled}} · {{key MaxUptimeHours}} · {{key MaxMemoryGB}} · {{key MemoryMinUptimeHours}} · {{key OnlyWhenEmpty}} · {{key EmptyMinutes}} · {{key MaxWaitHours}} · {{key DailyTimes}} · {{key WarnMinutes}} · {{key MinUptimeMinutes}} · {{key RequestFileEnabled}} · {{key ShutdownRequestEnabled}} · {{key SettingsRequestEnabled}} · {{key ExitCode}} |
| 4 - Messages | {{key WarningLanguage}} · {{key TextWarnMinutes}} · {{key TextWarnOneMinute}} · {{key TextRestartingNow}} |
| 5 - Discord | {{key DiscordWebhookUrl}} · {{key DiscordStops}} · {{key DiscordOnline}} · {{key DiscordSettings}} |

Every entry carries its own description and range in the file.

</details>

---

{{rune ᛟ | CREDITS | THANK YOU | 1b1b1b | c9a227 | 1b1b1b}}

**Needs:** BepInExPack for Valheim · **Carries:** ServerSync by blaxxun · **Companion:** *Watchy McRealmface*, the desktop widget · *Made by Wubarrk.*

<details>
<summary>ᛟ <b>The runes on this page</b>: every banner is sealed with one</summary>

{{runes}}

</details>
