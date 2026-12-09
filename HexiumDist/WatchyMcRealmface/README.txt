Watchy McRealmface 1.3.2, the desktop widget for this mod (optional; the mod works without it).

It is Microsoft Azure signed: the exe carries a code signature from Microsoft Azure Trusted Signing (signer "ross gilson",
timestamped). Check it: right-click WatchyMcRealmface.exe, Properties, Digital Signatures.

It runs on your own Windows PC, not on the server. Copy WatchyMcRealmface-1.3.2-win-x64.zip out of the mod folder, unzip it,
and run install.ps1 (right-click, Run with PowerShell). The Realms window opens: press Add, choose FTP, and give your host's
FTP address (host:21), user and password. The status file is /BepInEx/config/RebootyMcRealmface/status.json (already filled in).
Press Save. A server on your own network: choose Folder instead, and give its folder. It does not start with Windows unless you turn that on (right-click the widget). The password is kept under Windows' own protection.

The same zip, with its checksum and notes: https://github.com/RGlabs84/WatchyMcRealmface/releases/tag/v1.3.2