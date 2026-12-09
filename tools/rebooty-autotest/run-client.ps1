# run-client.ps1 [-Keep] [-Dry] : RebootyMcRealmface's CLIENT test on Windows. Copied from Njord's tools/njord-autotest/run-mp.ps1
# (the two-party rig), cut to what a server-only mod needs: one throwaway dedicated server running the mod, and the real Valheim
# client (windowed 1920 x 1080, Autotester Standard v2.2) joining it with only the test driver installed. The checks are in src/Client.cs.
#
# ALWAYS through the gate, from the mod folder (a server AND a client: one heavy job), and only on the owner's go (it takes the screen
# for about 10 minutes):
#     powershell -NoProfile -ExecutionPolicy Bypass -File $env:USERPROFILE\valheim-testbed\heavy.ps1 8G rebooty-client powershell -NoProfile -ExecutionPolicy Bypass -File tools\rebooty-autotest\run-client.ps1
# Needs: Steam running, both Valheim installs, both builds (the packaged HexiumDist\plugins\RebootyMcRealmface.dll and
# tools\rebooty-autotest\bin\RebootyAutoTest.dll).
# Safety (Autotester Standard rules 2 to 4): private mirrored game copies, saves in the run folder, the registry exported and put back,
# the real game data hashed before and after.
# Results: %USERPROFILE%\valheim-testbed\autotest-rebooty-client\runs\<stamp>\ . Exit 0 PASS, 1 FAIL, 2 setup error, 3 not safe, 4 NOT ASSESSED.
# -End shutdown (0.2.0): the short run for shutdowns: a planned one with its warning, called off, then a real one that must end with code 0,
#   and the Discord posts, caught by tools\webhook_temp.py on this machine.
param([switch]$Keep, [switch]$Dry, [ValidateSet('restart', 'shutdown')][string]$End = 'restart')
$ErrorActionPreference = "Stop"

$Here = $PSScriptRoot
$Mod = (Resolve-Path "$Here\..\..").Path
$LT = (Resolve-Path "$Mod\..\libs-Tools").Path
$BepZip = "$LT\denikson-BepInExPack_Valheim-5.4.2360.zip"
$SteamRoot = "C:\Program Files (x86)\Steam"
$SteamClient = "$SteamRoot\steamapps\common\Valheim"
$SteamServer = "$SteamRoot\steamapps\common\Valheim dedicated server"
$TB = "$env:USERPROFILE\valheim-testbed"
$Base = "$TB\autotest-rebooty-client"
$ClientGame = "$Base\client-game"
$ServerGame = "$Base\server-game"
$Pack = "$Base\pack"
$ModDll = "$Mod\HexiumDist\plugins\RebootyMcRealmface.dll"   # the packaged DLL: test the build you ship
$DriverDll = "$Here\bin\RebootyAutoTest.dll"
$Port = 2640; $Password = "rebooty2640"   # throwaway local test server only, not public
$ExitWanted = 3
$Ts = Get-Date -Format yyyyMMdd-HHmmss
$W = "$Base\runs\$Ts"

function Log($text) { $line = "[client $(Get-Date -Format HH:mm:ss)] $text"; Write-Output $line; Add-Content "$W\rig.log" $line -Encoding utf8 }

# ---- preflight ---------------------------------------------------------------------------------------------------------------------------------------
foreach ($f in @($ModDll, $DriverDll, $BepZip, "$SteamServer\valheim_server.exe", "$SteamClient\valheim.exe")) { if (-not (Test-Path $f)) { Write-Output "missing $f"; exit 2 } }
$newer = @(Get-ChildItem $Mod -Filter *.cs -File | Where-Object { $_.LastWriteTime -gt (Get-Item $ModDll).LastWriteTime })
if ($newer.Count -gt 0) { Write-Output "the mod source is newer than $ModDll ($($newer[0].Name)): rebuild first"; exit 2 }
$newerDrv = @(Get-ChildItem "$Here\src" -Filter *.cs -File | Where-Object { $_.LastWriteTime -gt (Get-Item $DriverDll).LastWriteTime })
if ($newerDrv.Count -gt 0) { Write-Output "the driver source is newer than $DriverDll ($($newerDrv[0].Name)): rebuild first"; exit 2 }
if (-not (Get-Process steam -ErrorAction SilentlyContinue)) { Write-Output "REFUSING: Steam is not running"; exit 3 }
$foreign = @(Get-Process valheim, valheim_server -ErrorAction SilentlyContinue)
if ($foreign.Count -gt 0) { Write-Output "REFUSING: a Valheim client or server is already running (pid $($foreign.Id -join ', '))"; exit 3 }
$used = @(Get-NetUDPEndpoint -ErrorAction SilentlyContinue | ForEach-Object LocalPort)
if ($used -contains $Port -or $used -contains ($Port + 1)) { Write-Output "REFUSING: UDP $Port or $($Port + 1) is in use"; exit 3 }
$freeMb = [int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1024)
if ($freeMb -lt 7000) { Write-Output "REFUSING: only $freeMb MB of RAM free (a server and a client need about 6 GB)"; exit 3 }
$ModSha = (Get-FileHash $ModDll).Hash.ToLower()
Write-Output "RebootyMcRealmface sha256 $ModSha, driver $((Get-FileHash $DriverDll).Hash.Substring(0,12)), port $Port, $freeMb MB free"
if ($Dry) { exit 0 }

New-Item -ItemType Directory -Force $W, "$W\saves", "$W\client-saves", "$W\client" | Out-Null
Log "run $Ts, DLL $ModSha"

# ---- private game copies and profiles: the server gets the mod, the client gets only the driver -------------------------------------------------------
if (-not (Test-Path "$Pack\BepInExPack_Valheim")) { Expand-Archive $BepZip $Pack -Force }
$bp = "$Pack\BepInExPack_Valheim"
function Install-Profile($game, $plugin, $folder) {
    Copy-Item "$bp\winhttp.dll", "$bp\doorstop_config.ini" $game -Force
    if (Test-Path "$game\BepInEx") { Remove-Item "$game\BepInEx" -Recurse -Force }
    New-Item -ItemType Directory -Force "$game\BepInEx\config", "$game\BepInEx\plugins\$folder" | Out-Null
    Copy-Item "$bp\BepInEx\core" "$game\BepInEx\" -Recurse -Force
    Copy-Item "$bp\BepInEx\config\BepInEx.cfg" "$game\BepInEx\config\" -Force
    Copy-Item $plugin "$game\BepInEx\plugins\$folder\" -Force
}
foreach ($pair in @(@($SteamClient, $ClientGame), @($SteamServer, $ServerGame))) {
    Log "mirroring $($pair[0]) into $($pair[1]) (first time: a few GB; afterwards only what changed)"
    robocopy $pair[0] $pair[1] /MIR /XD BepInEx /XF winhttp.dll doorstop_config.ini /R:2 /W:5 /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { Log "copying failed (robocopy $LASTEXITCODE)"; exit 2 }
}
Install-Profile $ServerGame $ModDll "Wubarrk-RebootyMcRealmface"
Install-Profile $ClientGame $DriverDll "RebootyAutoTest"
$utf8 = New-Object System.Text.UTF8Encoding($false)
[IO.File]::WriteAllText("$ServerGame\BepInEx\config\wubarrk.rebootymcrealmface.cfg", @"
[1 - General]
ServerName = Rebooty Client Test
[2 - Status]
StatusIntervalSeconds = 5
[3 - Restarter]
RestarterEnabled = true
MaxUptimeHours = 0.01
OnlyWhenEmpty = true
EmptyMinutes = 0
MaxWaitHours = 0
WarnMinutes = 10,5,1
MinUptimeMinutes = 5
ExitCode = $ExitWanted
[4 - Messages]
WarningLanguage = English
"@, $utf8)
$hook = $null; $hookOut = "$W\webhook.txt"
if ($End -eq 'shutdown') {
    $cfgFile = "$ServerGame\BepInEx\config\wubarrk.rebootymcrealmface.cfg"
    [IO.File]::WriteAllText($cfgFile, (([IO.File]::ReadAllText($cfgFile) -replace 'RestarterEnabled = true', 'RestarterEnabled = false') + "`n[5 - Discord]`nDiscordWebhookUrl = http://127.0.0.1:28472/hook-client-77`n"), $utf8)
}
$ServerFolder = "$ServerGame\BepInEx\config\RebootyMcRealmface"
New-Item -ItemType Directory -Force $ServerFolder | Out-Null
Get-ChildItem "$ClientGame\BepInEx\plugins", "$ServerGame\BepInEx\plugins" -Recurse -Filter *.dll | Get-FileHash | ForEach-Object { "$($_.Hash)  $($_.Path)" } | Set-Content "$W\dll.sha256"

# ---- safety baseline ---------------------------------------------------------------------------------------------------------------------------------
$RealData = @("$env:USERPROFILE\AppData\LocalLow\IronGate") + @(Get-ChildItem "$SteamRoot\userdata" -Directory -ErrorAction SilentlyContinue | ForEach-Object { "$($_.FullName)\892970" } | Where-Object { Test-Path $_ })
function Hash-Real { $rows = foreach ($d in $RealData) { if (Test-Path $d) { Get-ChildItem $d -Recurse -File -Force -ErrorAction SilentlyContinue | ForEach-Object { "$((Get-FileHash $_.FullName -ErrorAction SilentlyContinue).Hash)  $($_.FullName)" } } }; @($rows | Sort-Object) }
$realBefore = Hash-Real
$RegKey = "HKCU\Software\IronGate"
$hadReg = $false
cmd /c "reg query `"$RegKey`" >nul 2>&1"
if ($LASTEXITCODE -eq 0) { cmd /c "reg export `"$RegKey`" `"$W\registry-before.reg`" /y >nul 2>&1"; $hadReg = $true }
Log "safety baseline: $($realBefore.Count) real game-data file(s) hashed; registry $RegKey $(if ($hadReg) { 'exported' } else { 'absent' })"

# ---- server, then the client ----------------------------------------------------------------------------------------------------------------------------
$Vars = "SteamAppId", "RB_AUTOTEST_OUT", "RB_AUTOTEST_TIMEOUT", "RB_AUTOTEST_SAVEDIR", "RB_MP_TARGET", "RB_MP_PASSWORD", "RB_SERVER_FOLDER", "RB_END"
function Clear-Env { foreach ($v in $Vars) { Remove-Item "Env:\$v" -ErrorAction SilentlyContinue } }
$server = $null; $client = $null; if ($End -eq 'shutdown') { $ExitWanted = 0 }; $ranToEnd = $false; $serverExit = $null
$ServerLog = "$W\server-console.log"
try {
    if ($End -eq 'shutdown') { $hook = Start-Process python -ArgumentList @('-X', 'utf8', '-I', "`"$Mod\tools\webhook_temp.py`"", '28472', "`"$hookOut`"") -PassThru -WindowStyle Hidden }
    Clear-Env; $env:SteamAppId = "892970"
    $server = Start-Process "$ServerGame\valheim_server.exe" -WorkingDirectory $ServerGame -PassThru -WindowStyle Hidden -ArgumentList @(
        "--doorstop-enabled", "true", "--doorstop-target-assembly", "`"$ServerGame\BepInEx\core\BepInEx.Preloader.dll`"",
        "-nographics", "-batchmode", "-name", "RebootyClientTest", "-port", "$Port", "-world", "RebootyClientTest", "-password", $Password,
        "-public", "0", "-savedir", "`"$W\saves`"", "-saveinterval", "1800", "-logFile", "`"$ServerLog`"")
    $null = $server.Handle
    Clear-Env
    $t0 = Get-Date; $up = $false
    while (-not $server.HasExited -and ((Get-Date) - $t0).TotalSeconds -lt 400) {
        Start-Sleep -Seconds 2
        if (Select-String -Path $ServerLog -Pattern "Opened Steam server" -Quiet -ErrorAction SilentlyContinue) { $up = $true; break }
    }
    if (-not $up) { throw "the server did not open for joins" }
    Log "server up, pid $($server.Id), after $([int]((Get-Date) - $t0).TotalSeconds) s"

    $O = "$W\client"
    Clear-Env
    $env:SteamAppId = "892970"; $env:RB_AUTOTEST_OUT = $O; $env:RB_AUTOTEST_TIMEOUT = "1200"; $env:RB_AUTOTEST_SAVEDIR = "$W\client-saves"
    $env:RB_MP_TARGET = "127.0.0.1:$Port"; $env:RB_MP_PASSWORD = $Password; $env:RB_SERVER_FOLDER = $ServerFolder; $env:RB_END = $End
    $client = Start-Process "$ClientGame\valheim.exe" -WorkingDirectory $ClientGame -PassThru -ArgumentList @(
        "--doorstop-enabled", "true", "--doorstop-target-assembly", "`"$ClientGame\BepInEx\core\BepInEx.Preloader.dll`"",
        "-screen-fullscreen", "0", "-screen-width", "1920", "-screen-height", "1080", "-logFile", "`"$O\Player.log`"")
    Clear-Env
    Log "client started (pid $($client.Id); a Valheim window opens)"
    $t0 = Get-Date; $doneAt = $null
    while (-not $client.HasExited -and ((Get-Date) - $t0).TotalSeconds -lt 1300) {
        if (-not $doneAt -and (Test-Path "$O\done.txt")) { $doneAt = Get-Date }
        if ($doneAt -and ((Get-Date) - $doneAt).TotalSeconds -gt 90) { break }
        Start-Sleep -Seconds 2
    }
    if (-not $client.HasExited) { Log "client still up: stopping it"; $client.CloseMainWindow() | Out-Null; if (-not $client.WaitForExit(20000)) { $client.Kill() } }
    if ($server.WaitForExit(120000)) { $serverExit = $server.ExitCode; Log "server quit by itself, exit code $serverExit" }
    $ranToEnd = $true
}
catch { Log "stopped early: $($_.Exception.Message)" }
finally {
    $ErrorActionPreference = "Continue"
    if ($client -and -not $client.HasExited) { $client.Kill() }
    if ($server -and -not $server.HasExited) {
        [IO.File]::WriteAllText("$ServerFolder\restart-request.txt", "0", $utf8)
        if (-not $server.WaitForExit(60000)) { Stop-Process -Id $server.Id -Force; Start-Sleep -Seconds 3 }
    }
    Clear-Env
    if ($hook) { Stop-Process -Id $hook.Id -Force -ErrorAction SilentlyContinue }
    Copy-Item "$ServerGame\BepInEx\LogOutput.log" "$W\server-LogOutput.log" -ErrorAction SilentlyContinue
    Copy-Item "$ClientGame\BepInEx\LogOutput.log" "$W\client\LogOutput.log" -ErrorAction SilentlyContinue
    Copy-Item "$ServerFolder\status.json" "$W\server-status-last.json" -ErrorAction SilentlyContinue
    if ($hadReg) {
        cmd /c "reg delete `"$RegKey`" /f >nul 2>&1"; cmd /c "reg import `"$W\registry-before.reg`" >nul 2>&1"
        cmd /c "reg export `"$RegKey`" `"$W\registry-restored.reg`" /y >nul 2>&1"
        $regOk = -not (Compare-Object (Get-Content "$W\registry-before.reg") (Get-Content "$W\registry-restored.reg"))
    } else { cmd /c "reg query `"$RegKey`" >nul 2>&1"; if ($LASTEXITCODE -eq 0) { cmd /c "reg delete `"$RegKey`" /f >nul 2>&1" }; $regOk = $true }
    $realAfter = Hash-Real
    $realDiff = @(Compare-Object $realBefore $realAfter | ForEach-Object { "$($_.SideIndicator) $($_.InputObject)" })
}

# ---- the verdict --------------------------------------------------------------------------------------------------------------------------------------
$rows = @()
if (Test-Path "$W\client\results.txt") { $rows += Get-Content "$W\client\results.txt" -Encoding utf8 | Where-Object { $_ -match '^(PASS|FAIL|INFO|WARN|SKIP)' } | ForEach-Object { "[client] $_" } }
$S = if (Test-Path "$W\server-LogOutput.log") { Get-Content "$W\server-LogOutput.log" -Encoding utf8 } else { @() }
function SHas($rx) { @($S | Where-Object { $_ -match $rx }).Count -gt 0 }
$seen = if (Test-Path "$W\client\restart-seen.txt") { [datetime](Get-Content "$W\client\restart-seen.txt") } else { $null }
$ok = Get-ChildItem "$W\saves\worlds_local\RebootyClientTest" -Filter '_main.*.ok' -ErrorAction SilentlyContinue | Sort-Object LastWriteTime | Select-Object -Last 1
function Row($pass, $text) { "[server] $(if ($pass) { 'PASS' } else { 'FAIL' })  $text" }
if ($End -eq 'restart') {
$rows += Row (SHas '\[Told everyone\] Server restart in 2 minutes\.') "the server sent 'in 2 minutes' for a restart asked 2 minutes out"
$rows += Row (SHas 'planned restart called off by restart-cancel\.txt') "the server logged the cancel"
$rows += Row (SHas 'RESTARTING: requested by the admin') "the server restarted on the second request"
} else {
$posts = if (Test-Path $hookOut) { @(Get-Content $hookOut -Encoding utf8) } else { @() }
$rows += Row (SHas 'planned shutdown called off by restart-cancel\.txt') "the server logged that the shutdown was called off"
$rows += Row (SHas 'SHUTTING DOWN: requested by the admin') "the server shut down on the second request"
$rows += Row (@($posts | Where-Object { $_ -match 'shuts down <t:\d+:t> \(<t:\d+:R>\)' }).Count -eq 2) "Discord is told of each planned shutdown, with a time every reader sees in their own clock"
$rows += Row (@($posts | Where-Object { $_ -match 'was called off' }).Count -eq 1) "Discord is told that it was called off"
$rows += Row (@($posts | Where-Object { $_ -match 'is shutting down now' }).Count -eq 1) "Discord is told when it happens"
$rows += Row ($posts.Count -gt 0 -and @($posts | Where-Object { $_ -notmatch '"allowed_mentions":\{"parse":\[\]\}' }).Count -eq 0) "no post can ping anybody ($($posts.Count) posts)"
}
$rows += Row ($ok -and $seen -and $ok.LastWriteTimeUtc -ge $seen.ToUniversalTime().AddMinutes(-2)) "a finished world save (_main.N.ok) at the restart ($(if ($ok) { $ok.LastWriteTime.ToString('HH:mm:ss') } else { 'none' }))"
$rows += Row ($serverExit -eq $ExitWanted) "the server quit by itself with exit code $ExitWanted (got $serverExit)"
$rows += "[rig] $(if ($regOk) { 'PASS' } else { 'FAIL' })  the game's registry settings ($RegKey) are exactly as before"
$rows += "[rig] $(if ($realDiff.Count -eq 0) { 'PASS' } else { 'FAIL' })  the real game data ($($realBefore.Count) file(s)) is byte-identical before and after$(if ($realDiff.Count) { ': SAFETY VIOLATION ' + (($realDiff | Select-Object -First 3) -join ' | ') })"
[IO.File]::WriteAllLines("$W\results.txt", [string[]]$rows, $utf8)   # no byte-order mark: the design check reads line 1
$nPass = @($rows | Where-Object { $_ -match '\] PASS' }).Count; $nFail = @($rows | Where-Object { $_ -match '\] FAIL' }).Count; $nSkip = @($rows | Where-Object { $_ -match '\] SKIP' }).Count
$nErr = 0
foreach ($f in @("$W\client\LogOutput.log", "$W\server-LogOutput.log")) { if (Test-Path $f) { $hits = @(Select-String -Path $f -Pattern '\[(Error|Fatal)|Exception' | Where-Object { $_.Line -notmatch 'RESULT' -and $_.Line -match '(?i)rebooty' }); $nErr += $hits.Count; $hits | Select-Object -First 5 | ForEach-Object { "    $($_.Line)" } } }
$why = if (-not $ranToEnd) { "the run stopped early (see rig.log)" } elseif (-not ($rows -match 'then the server goes')) { "the client never reached its last check" } elseif ($nSkip) { "$nSkip check(s) skipped" } else { "" }
Get-Content "$W\results.txt" -Encoding utf8
$v = if ($nFail -gt 0 -or $nErr -gt 0) { "FAIL" } elseif ($why) { "NOT ASSESSED" } else { "PASS" }
Write-Output ""
Write-Output "==== VERDICT: $v  ($nPass pass, $nFail fail, $nSkip skipped of $($nPass + $nFail + $nSkip) checks; $nErr RebootyMcRealmface error lines; DLL $($ModSha.Substring(0,12)))"
if ($why) { Write-Output "     not assessed because: $why" }
Write-Output "all output: $W"
[IO.File]::AppendAllText("$W\results.txt", "VERDICT: $v`r`n", $utf8)
if (-not $Keep) { Remove-Item "$W\client-saves" -Recurse -Force -ErrorAction SilentlyContinue }
exit $(switch ($v) { "PASS" { 0 } "FAIL" { 1 } default { 4 } })
