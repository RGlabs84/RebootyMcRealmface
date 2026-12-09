<!-- README schema v3 -->
<!-- README schema v3.1 -->
<!-- README schema v4 -->
<!-- README schema v4.1 -->
# 🐏 RebootyMcRealmface

![ᛉ REBOOTYMCREALMFACE · THE SERVER RESTARTS ITSELF, AND SAYS SO](https://img.shields.io/badge/REBOOTYMCREALMFACE-THE_SERVER_RESTARTS_ITSELF%2C_AND_SAYS_SO-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxM1YxTTUgNkwxIDJNNSA2TDkgMiIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjN2VjYzliIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)
![VERSION · 0.2.1](https://img.shields.io/badge/VERSION-0.2.1-8b1e1e?style=for-the-badge&labelColor=1b1b1b)
![SERVER ONLY · NOTHING FOR PLAYERS TO INSTALL](https://img.shields.io/badge/SERVER_ONLY-NOTHING_FOR_PLAYERS_TO_INSTALL-1f4e79?style=for-the-badge&labelColor=1b1b1b)

| ⏱️ **Uptime** | 🧠 **Memory** | 🕓 **Daily times** | 📣 **10 languages** |
|:-:|:-:|:-:|:-:|
| restart after hours up | restart when it bloats | restart on the clock | warnings players can read |

> *"A ram does not ask the gate whether it is ready. It lowers its head, gives fair warning, and goes through."*

### A restarter for your Valheim server that warns, saves, and steps aside.

RebootyMcRealmface runs on the dedicated server only. It restarts the server when it has been up too long, when it holds too much memory, at set times of day, or when you ask, and it waits for an empty server first if you want it to.

Rented hosts such as G-Portal give you no shell, only FTP. So the mod also writes a small status file you can read over FTP, and the **Watchy McRealmface** desktop widget shows it: uptime, memory, who is on, and what the restarter is about to do.

---

![ᛞ NEW IN 0.2.1 · OFF UNTIL YOU SAY SO](https://img.shields.io/badge/NEW_IN_0.2.1-OFF_UNTIL_YOU_SAY_SO-8b1e1e?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAyVjEyTDkgMlYxMkwxIDIiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2JmODM4MyIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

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
| **give it a Discord webhook** (`DiscordWebhookUrl`) | posts restarts, shutdowns and when it is up, in your language, without ever pinging anybody |

---

![ᚾ BEFORE YOU INSTALL · READ THIS](https://img.shields.io/badge/BEFORE_YOU_INSTALL-READ_THIS-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxVjEzTTIgNUw4IDkiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2Q3YmM3OCIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

| | If… | Then… |
|---|---|---|
| 🏰 | you run a **dedicated server** | install it there only. Players install nothing. |
| 🔁 | your host must start the server again | the mod saves and quits with `ExitCode` (default 1). Most hosts bring a server back after a stop that is not 0; if yours restarts on any exit, set it to 0. **Check your host's panel once.** |
| 💤 | you only want the status file | leave `RestarterEnabled` off: nothing restarts unless you drop a request file |

---

![ᛇ I · THE RESTART](https://img.shields.io/badge/I-THE_RESTART-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxVjEzTTUgMUw4IDRNNSAxM0wyIDEwIiBmaWxsPSJub25lIiBzdHJva2U9IiM3ZWNjOWIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D)

**Due, then empty, then warned, then saved, then gone.**

| When | It |
|---|---|
| ⏱️ **up `MaxUptimeHours` hours** | the restart is due |
| 🧠 **at `MaxMemoryGB` GB of memory** after `MemoryMinUptimeHours` hours | the restart is due |
| 🫥 **due, and empty for `EmptyMinutes` minutes** | it restarts, with nobody to warn (`OnlyWhenEmpty`) |
| 👥 **due, with players on for `MaxWaitHours` hours** | it stops waiting: it warns, then restarts |
| 🕓 **a time in `DailyTimes`** | it warns, then restarts at that time, players or not |
| 📄 **`restart-request.txt` appears** | it restarts after the minutes in the file (0 = now); `restart-cancel.txt` calls it off |
| 🌙 **`shutdown-request.txt` appears** | the same, but it ends with exit code 0 and stays down, unless your host restarts on any exit (`ShutdownRequestEnabled`) |
| 🐣 **up less than `MinUptimeMinutes` minutes** | nothing restarts, except on request |

Before it goes, the world is saved. Then the server quits with `ExitCode`, and your host starts it again.

---

![ᚱ II · THE WARNINGS](https://img.shields.io/badge/II-THE_WARNINGS-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNEwzIDdMOCAxMyIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjN2VjYzliIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

**Players on the server are told at each of `WarnMinutes` minutes, and once more as it goes.**

| Setting | What it does |
|---|---|
| `WarningLanguage` | English, German, French, Spanish, Portuguese (Brazil), Russian, Polish, Chinese, Korean or Japanese. A server cannot tell each player's language, so you pick one. The nine beside English are machine translations for now. |
| `TextWarnMinutes` · `TextWarnOneMinute` · `TextRestartingNow` | your own words instead, `{0}` for the minutes |

---

![ᚨ III · THE STATUS FILE](https://img.shields.io/badge/III-THE_STATUS_FILE-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgMUw4IDVNMyA1TDggOSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjN2VjYzliIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

**`BepInEx/config/RebootyMcRealmface/status.json`, rewritten every `StatusIntervalSeconds` seconds.**

| It holds | Notes |
|---|---|
| uptime, memory now and at its peak | measured on the server, live |
| who is online, with their platform | off with `StatusIncludeNames` |
| what the restarter is doing | "not due", "due, empty for 12 of 30 min", "planned restart at 04:00" |
| the settings in force, and the answer to the last change | a webhook address is never in it: it only says "set" |

The **Watchy McRealmface** widget for Windows reads it over FTP (with your host's own login) or from a folder on your own network, and leaves the request files for you. It is in this package's `WatchyMcRealmface` folder, and on GitHub. The exe is **Microsoft Azure signed** (Microsoft Azure Trusted Signing, signer "ross gilson"). Turn the file off with `StatusFileEnabled`.

**The Manage button on each card changes that realm's rules, reboots it or shuts it down.** It asks first, and your server checks every value itself:

![One realm's card in the Watchy McRealmface app, with its Manage button](https://raw.githubusercontent.com/RGlabs84/WatchyMcRealmface/v1.3.2/docs/shots/app-11-card-manage.png)

*The Watchy McRealmface app: every realm's card has a Manage button.*

![The Manage window in the Watchy McRealmface app: restart rules, Discord webhook, Reboot now and Shut down buttons](https://raw.githubusercontent.com/RGlabs84/WatchyMcRealmface/v1.3.2/docs/shots/app-09-manage-window.png)

*The Watchy McRealmface app: one realm's rules, as its server reports them.*

![The Watchy McRealmface app asks before a shutdown and wants the realm's name typed](https://raw.githubusercontent.com/RGlabs84/WatchyMcRealmface/v1.3.2/docs/shots/app-10-shutdown-question.png)

*The Watchy McRealmface app: are you sure? A shutdown wants the name typed.*

The app also gives you Windows notifications before, during and after a restart:

![Windows notification from the Watchy McRealmface app: Emberfall will restart soon, in about 4 minutes if the hall stays empty](https://raw.githubusercontent.com/RGlabs84/WatchyMcRealmface/v1.3.2/docs/shots/app-06-notice-will-restart.png)

*The Watchy McRealmface app, before: a realm will restart soon.*

![Windows notification from the Watchy McRealmface app: Emberfall is restarting, the world is being saved](https://raw.githubusercontent.com/RGlabs84/WatchyMcRealmface/v1.3.2/docs/shots/app-07-notice-restarting.png)

*The Watchy McRealmface app, during: the realm is restarting.*

![Windows notification from the Watchy McRealmface app: Emberfall is back up, the restart is complete](https://raw.githubusercontent.com/RGlabs84/WatchyMcRealmface/v1.3.2/docs/shots/app-08-notice-back-up.png)

*The Watchy McRealmface app, after: the realm is back up.*

The server also publishes uptime, memory, players and the next restart as Steam server rules (`rb_up`, `rb_mem`, `rb_n`, `rb_rs`, `rb_sd`), never names: `SteamRulesEnabled`. **Steam-only servers only:** a crossplay server answers no Steam query, so there the widget reads the status file over FTP.

---

![ᚹ IV · DISCORD](https://img.shields.io/badge/IV-DISCORD-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNEwzIDciIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzdlY2M5YiIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

**One webhook for each server, so every realm can speak in its own channel.**

| It posts | Turn it off with |
|---|---|
| a planned restart or shutdown, in each reader's own clock; when it happens; when it is called off | `DiscordStops` |
| that the server is up | `DiscordOnline` |
| settings changed from the widget (off unless you turn it on) | `DiscordSettings` |

The address is a secret. It stays in the server's config: never synced to players, never in the log or the status file.

---

![ᛃ THE LEDGER · RESTARTER DEFAULTS](https://img.shields.io/badge/THE_LEDGER-RESTARTER_DEFAULTS-3d3d3d?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNCAyTDEgNUw0IDhNNiA2TDkgOUw2IDEyIiBmaWxsPSJub25lIiBzdHJva2U9IiM5NDk0OTQiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D)

**What the restarter is set to out of the box.** All set on the server.

| Dial | Setting | Default | Range |
|---|---|---|---|
| restarter on | `RestarterEnabled` | **false** | on / off |
| restart after, hours up (0 = never) | `MaxUptimeHours` | **12** | 0 to 720 |
| restart at, GB of memory (0 = never) | `MaxMemoryGB` | **0** | 0 to 256 |
| memory rule waits, hours up | `MemoryMinUptimeHours` | **2** | 0 to 720 |
| wait for an empty server | `OnlyWhenEmpty` | **true** | on / off |
| empty for, minutes | `EmptyMinutes` | **30** | 0 to 1,440 |
| stop waiting after, hours (0 = wait for ever) | `MaxWaitHours` | **0** | 0 to 168 |
| warn at, minutes before | `WarnMinutes` | **10,5,1** | see the config |
| never restart before, minutes up | `MinUptimeMinutes` | **15** | 0 to 1,440 |
| exit code for the host | `ExitCode` | **1** | 0 to 255 |
| language of the warnings | `WarningLanguage` | **English** | see the config |

---

![ᚠ THE TOOLBOX · QUICK START](https://img.shields.io/badge/THE_TOOLBOX-QUICK_START-1b1b1b?style=for-the-badge&labelColor=8b1e1e&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgNUw4IDFNMyA5TDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZThjMzVhIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

**First ten minutes:** drop `RebootyMcRealmface.dll` into the server's `BepInEx/plugins` → restart → open `BepInEx/config/wubarrk.rebootymcrealmface.cfg` → set `RestarterEnabled` to true and your times → save (it is read live, no restart).

<details>
<summary>🛠️ <b>Restart by hand, over FTP</b></summary>

| Put this file in `BepInEx/config/RebootyMcRealmface/` | It |
|---|---|
| `restart-request.txt` holding `10` | warns for 10 minutes, then restarts |
| `restart-request.txt` holding `0` | restarts now (the world is saved first) |
| `shutdown-request.txt` holding `10` or `0` | the same, then stays down |
| `restart-cancel.txt` | calls off a planned restart or shutdown |
| `settings-request.txt` holding lines such as `MaxUptimeHours = 48` | changes those settings, all or none (`SettingsRequestEnabled`) |

The mod deletes each file once it has read it (`RequestFileEnabled`).

</details>

---

![ᚷ MULTIPLAYER · WHO NEEDS WHAT](https://img.shields.io/badge/MULTIPLAYER-WHO_NEEDS_WHAT-1f4e79?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAxTDkgMTNNOSAxTDEgMTMiIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzgzOWRiNSIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

| 🌍 Works with vanilla players | 🏰 Needs it on the server | 🤝 Needs it on both ends |
|---|---|---|
| everyone: the warnings are the game's own messages | everything: it is a server-only mod | nothing |

---

![ᛚ SETTINGS · SERVER CONFIG](https://img.shields.io/badge/SETTINGS-SERVER_CONFIG-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZDdiYzc4IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

`BepInEx/config/wubarrk.rebootymcrealmface.cfg` **on the server**, read live (checked every 5 s).

<details>
<summary>🔒 <b>Server</b>: every setting lives on the server</summary>

| Section | Settings |
|---|---|
| 1 - General | `ServerConfigLocked` · `ServerName` |
| 2 - Status | `StatusFileEnabled` · `StatusIntervalSeconds` · `StatusIncludeNames` · `SteamRulesEnabled` |
| 3 - Restarter | `RestarterEnabled` · `MaxUptimeHours` · `MaxMemoryGB` · `MemoryMinUptimeHours` · `OnlyWhenEmpty` · `EmptyMinutes` · `MaxWaitHours` · `DailyTimes` · `WarnMinutes` · `MinUptimeMinutes` · `RequestFileEnabled` · `ShutdownRequestEnabled` · `SettingsRequestEnabled` · `ExitCode` |
| 4 - Messages | `WarningLanguage` · `TextWarnMinutes` · `TextWarnOneMinute` · `TextRestartingNow` |
| 5 - Discord | `DiscordWebhookUrl` · `DiscordStops` · `DiscordOnline` · `DiscordSettings` |

Every entry carries its own description and range in the file.

</details>

---

![ᛟ CREDITS · THANK YOU](https://img.shields.io/badge/CREDITS-THANK_YOU-1b1b1b?style=for-the-badge&labelColor=c9a227&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMiAxM0w4IDZMNSAyTDIgNkw4IDEzIiBmaWxsPSJub25lIiBzdHJva2U9IiMxYjFiMWIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D)

**Needs:** BepInExPack for Valheim · **Carries:** ServerSync by blaxxun · **Companion:** *Watchy McRealmface*, the desktop widget · *Made by Wubarrk.*

<details>
<summary>ᛟ <b>The runes on this page</b>: every banner is sealed with one</summary>

| Rune | Means | Seals |
|---|---|---|
| ![ᛉ Algiz](https://img.shields.io/badge/-ALGIZ-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxM1YxTTUgNkwxIDJNNSA2TDkgMiIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjN2VjYzliIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | the elk, protection | the name: the server's own restarter |
| ![ᛞ Dagaz](https://img.shields.io/badge/-DAGAZ-8b1e1e?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAyVjEyTDkgMlYxMkwxIDIiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2JmODM4MyIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | dawn, a new day | what is new |
| ![ᚾ Nauthiz](https://img.shields.io/badge/-NAUTHIZ-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxVjEzTTIgNUw4IDkiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2Q3YmM3OCIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | need, what must be | what you need to know first |
| ![ᛇ Eihwaz](https://img.shields.io/badge/-EIHWAZ-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxVjEzTTUgMUw4IDRNNSAxM0wyIDEwIiBmaWxsPSJub25lIiBzdHJva2U9IiM3ZWNjOWIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D) | the yew, endurance | the restart |
| ![ᚱ Raidho](https://img.shields.io/badge/-RAIDHO-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNEwzIDdMOCAxMyIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjN2VjYzliIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | the ride, the road | the warnings and the words |
| ![ᚨ Ansuz](https://img.shields.io/badge/-ANSUZ-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgMUw4IDVNMyA1TDggOSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjN2VjYzliIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | Odin's word, a message | the status for the widget |
| ![ᚹ Wunjo](https://img.shields.io/badge/-WUNJO-16a34a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNEwzIDciIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzdlY2M5YiIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | joy, fellowship | Discord |
| ![ᛃ Jera](https://img.shields.io/badge/-JERA-3d3d3d?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNCAyTDEgNUw0IDhNNiA2TDkgOUw2IDEyIiBmaWxsPSJub25lIiBzdHJva2U9IiM5NDk0OTQiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D) | the harvest, the year's reckoning | the ledger of defaults |
| ![ᚠ Fehu](https://img.shields.io/badge/-FEHU-1b1b1b?style=for-the-badge&labelColor=8b1e1e&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgNUw4IDFNMyA5TDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZThjMzVhIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | cattle, wealth earned | the toolbox |
| ![ᚷ Gebo](https://img.shields.io/badge/-GEBO-1f4e79?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAxTDkgMTNNOSAxTDEgMTMiIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzgzOWRiNSIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | the gift, give and take | multiplayer |
| ![ᛚ Laguz](https://img.shields.io/badge/-LAGUZ-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZDdiYzc4IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | water, the flow | the settings |
| ![ᛟ Othala](https://img.shields.io/badge/-OTHALA-1b1b1b?style=for-the-badge&labelColor=c9a227&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMiAxM0w4IDZMNSAyTDIgNkw4IDEzIiBmaWxsPSJub25lIiBzdHJva2U9IiMxYjFiMWIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D) | the homestead, heritage | the credits |

</details>
