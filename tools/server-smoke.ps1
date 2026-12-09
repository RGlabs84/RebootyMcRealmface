# server-smoke.ps1 [-Wait SEC] : headless dedicated-server smoke for RebootyMcRealmface on WINDOWS.
# Adapted from AwayFromHome's tools/server-smoke.ps1 (itself DvergrAllies' / BlightedHeart's).
#
# ALWAYS through the machine's gate:
#   powershell -NoProfile -ExecutionPolicy Bypass -File $env:USERPROFILE\valheim-testbed\heavy.ps1 6G rebooty-server <this file>
#
# Boots a private copy of the dedicated server (%USERPROFILE%\valheim-testbed\autotest-rebooty\server-game) with BepInEx 5.4.2360
# and RebootyMcRealmface, a fresh world, and a config with the restarter on, 5-second status and exit code 3. Then:
#   - the status file must appear and read right (schema, source, an empty server, uptime, memory, the restarter's verdict);
#   - a restart-request.txt holding 0 is dropped in by hand, as an admin would over FTP: the mod must take the file, save the
#     world (the world's .db is written after the request), say so in the log, and the process must exit by itself with code 3.
# Unlike the sibling smokes, the shutdown save IS checked here, because the mod quits on its own (no kill needed).
# The registry (HKCU\Software\IronGate) is exported before and put back after.
# Exit 0 PASS, 1 FAIL, 4 NOT ASSESSED, 2/3 could not run.
param([int]$Wait = 300)
$ErrorActionPreference = 'Stop'
$Mod = (Resolve-Path "$PSScriptRoot\..").Path
$LT = (Resolve-Path "$Mod\..\libs-Tools").Path
$Steam = 'C:\Program Files (x86)\Steam\steamapps\common\Valheim dedicated server'
$Base = "$env:USERPROFILE\valheim-testbed\autotest-rebooty"
$Game = "$Base\server-game"
$Pack = "$Base\pack\BepInExPack_Valheim"
$Dll = "$Mod\bin\Release\net472\RebootyMcRealmface.dll"
$Out = "$Base\server-" + (Get-Date -Format 'yyyyMMdd-HHmmss')
$Version = (Select-String "$Mod\Plugin.cs" -Pattern 'ModVersion = "([^"]+)"').Matches[0].Groups[1].Value
$ExitWanted = 3

foreach ($f in @($Dll, "$LT\denikson-BepInExPack_Valheim-5.4.2360.zip", "$Steam\valheim_server.exe")) { if (-not (Test-Path $f)) { Write-Output "smoke: missing $f"; exit 2 } }
$newer = @(Get-ChildItem $Mod -Include *.cs -Recurse -File | Where-Object { $_.FullName -notmatch '\\(bin|obj|tools)\\' -and $_.LastWriteTime -gt (Get-Item $Dll).LastWriteTime })
if ($newer.Count) { Write-Output "smoke: $($newer[0].Name) is newer than the DLL - rebuild first"; exit 2 }
if (@(Get-Process valheim_server -ErrorAction SilentlyContinue).Count -gt 0) { Write-Output 'smoke: a valheim_server is already running: not starting'; exit 3 }

New-Item -ItemType Directory -Force $Out, "$Out\saves" | Out-Null
robocopy $Steam $Game /MIR /XD BepInEx /XF winhttp.dll doorstop_config.ini /R:2 /W:5 /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { Write-Output "smoke: copying the server failed (robocopy $LASTEXITCODE)"; exit 2 }
if (-not (Test-Path $Pack)) { Expand-Archive "$LT\denikson-BepInExPack_Valheim-5.4.2360.zip" (Split-Path $Pack) -Force }
Copy-Item "$Pack\winhttp.dll", "$Pack\doorstop_config.ini" $Game -Force

$Prof = "$Out\profile"
foreach ($d in 'BepInEx\plugins\Wubarrk-RebootyMcRealmface', 'BepInEx\patchers', 'BepInEx\config') { New-Item -ItemType Directory -Force "$Prof\$d" | Out-Null }
Copy-Item "$Pack\BepInEx\core" "$Prof\BepInEx\" -Recurse
Copy-Item "$Pack\BepInEx\config\BepInEx.cfg" "$Prof\BepInEx\config\"
Copy-Item $Dll, ($Dll -replace '\.dll$', '.pdb') "$Prof\BepInEx\plugins\Wubarrk-RebootyMcRealmface\"
$utf8 = New-Object System.Text.UTF8Encoding($false)
[IO.File]::WriteAllText("$Prof\BepInEx\config\wubarrk.rebootymcrealmface.cfg", @"
[1 - General]
ServerName = Rebooty Smoke
[2 - Status]
StatusIntervalSeconds = 5
[3 - Restarter]
RestarterEnabled = true
MinUptimeMinutes = 0
ExitCode = $ExitWanted
[4 - Messages]
WarningLanguage = German
"@, $utf8)
$Folder = "$Prof\BepInEx\config\RebootyMcRealmface"
$Status = "$Folder\status.json"

$RegKey = 'HKCU\Software\IronGate'
cmd /c "reg export `"$RegKey`" `"$Out\registry-before.reg`" /y >nul 2>&1"
$used = @(Get-NetUDPEndpoint -ErrorAction SilentlyContinue | ForEach-Object LocalPort)
$Port = @(2584, 2586, 2588, 2590) | Where-Object { $used -notcontains $_ -and $used -notcontains ($_ + 1) } | Select-Object -First 1
if (-not $Port) { Write-Output 'smoke: ports 2584-2591 are all in use'; exit 3 }
"date $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); RebootyMcRealmface $Version sha256 $((Get-FileHash $Dll).Hash.ToLower()); port $Port" | Tee-Object "$Out\run-info.txt"

$env:SteamAppId = '892970'
$p = Start-Process -FilePath "$Game\valheim_server.exe" -WorkingDirectory $Game -PassThru -WindowStyle Hidden -ArgumentList @(
  '--doorstop-enabled', 'true', '--doorstop-target-assembly', "`"$Prof\BepInEx\core\BepInEx.Preloader.dll`"",
  '-nographics', '-batchmode', '-name', 'RebootySmoke', '-port', "$Port", '-world', 'RebootyDedi', '-password', 'rebooty1234',
  '-public', '0', '-savedir', "`"$Out\saves`"", '-logFile', "`"$Out\console.log`"")
$null = $p.Handle   # keep the handle so ExitCode can be read after it ends
Write-Output "smoke: server pid $($p.Id), port $Port, waiting up to ${Wait}s"
$ready = $false; $t0 = Get-Date
while (-not $p.HasExited -and ((Get-Date) - $t0).TotalSeconds -lt $Wait) {
  Start-Sleep -Seconds 5
  if (Select-String -Path "$Out\console.log" -Pattern 'Game server connected|Done generating locations|Opened Steam server' -Quiet -ErrorAction SilentlyContinue) {
    $ready = $true; Write-Output "smoke: server up after ~$([int]((Get-Date) - $t0).TotalSeconds) s; letting it run 20 s"; Start-Sleep -Seconds 20; break
  }
}

# ---- the status file, while running
$st = $null; $stErr = ''
try { $st = Get-Content $Status -Raw -Encoding utf8 | ConvertFrom-Json } catch { $stErr = $_.Exception.Message }
$sv = if ($st) { @($st.servers)[0] } else { $null }
Write-Output "==== status.json while running"; if (Test-Path $Status) { Get-Content $Status -Raw -Encoding utf8 } else { "(none) $stErr" }

# ---- the restart request
$requestAt = Get-Date
$exitedBefore = $p.HasExited
if (-not $p.HasExited) { [IO.File]::WriteAllText("$Folder\restart-request.txt", "0", $utf8) }
$quitBySelf = $p.WaitForExit(90000)
$code = if ($p.HasExited) { $p.ExitCode } else { $null }
$statusAfter = $null; try { $statusAfter = Get-Content $Status -Raw -Encoding utf8 | ConvertFrom-Json } catch { }
if (-not $p.HasExited) { Stop-Process -Id $p.Id -Force; Start-Sleep -Seconds 3 }
Remove-Item Env:\SteamAppId -ErrorAction SilentlyContinue
# 1.0 save layout: worlds_local\<world>\_main.<N>.ok marks a finished save (libs-Tools VALHEIM-1.0-SAVE-SYSTEM-FACTS.md)
$db = Get-ChildItem "$Out\saves\worlds_local\RebootyDedi" -Filter '_main.*.ok' -ErrorAction SilentlyContinue | Sort-Object LastWriteTime | Select-Object -Last 1

cmd /c "reg export `"$RegKey`" `"$Out\registry-after.reg`" /y >nul 2>&1"
$regDiff = @(Compare-Object (Get-Content "$Out\registry-before.reg") (Get-Content "$Out\registry-after.reg") | ForEach-Object { $_.InputObject })
$regKeys = @($regDiff | Where-Object { $_ -match '^"' } | ForEach-Object { ($_ -split '=')[0].Trim('"') } | Sort-Object -Unique)
$regForeign = @($regKeys | Where-Object { $_ -notmatch '^(unity\.player_session|unity_connect\.)' })
if ($regDiff.Count -gt 0) { cmd /c "reg delete `"$RegKey`" /f >nul 2>&1"; cmd /c "reg import `"$Out\registry-before.reg`" >nul 2>&1" }
cmd /c "reg export `"$RegKey`" `"$Out\registry-restored.reg`" /y >nul 2>&1"
$regRestored = -not (Compare-Object (Get-Content "$Out\registry-before.reg") (Get-Content "$Out\registry-restored.reg"))

$log = "$Prof\BepInEx\LogOutput.log"
$L = if (Test-Path $log) { Get-Content $log -Encoding utf8 } else { @() }
Write-Output '==== RebootyMcRealmface lines (BepInEx log)'
$L | Where-Object { $_ -match 'RebootyMcRealmface|\[Restarter\]|\[Steam\]|\[Told everyone\]' } | Select-Object -First 30
$allErrs = @($L | Where-Object { $_ -match '\[(Error|Fatal)|Exception|NullReference' })
$errs = @($allErrs | Where-Object { $_ -match 'RebootyMcRealmface|Restarter|StatusFile|SteamRules' })
Write-Output "==== $($allErrs.Count) error / exception line(s), $($errs.Count) naming RebootyMcRealmface"
$allErrs | Group-Object | ForEach-Object { "  $($_.Count)x $($_.Name)" } | Select-Object -First 20

$has = { param($rx) @($L | Where-Object { $_ -match $rx }).Count -gt 0 }
$why = ''
if (-not (Test-Path $log)) { $why = 'no BepInEx log: BepInEx never started' }
elseif ($exitedBefore) { $why = 'the server exited by itself before the request' }
elseif (-not $ready) { $why = "the world never came up within ${Wait}s" }
$checks = @(
  @("RebootyMcRealmface $Version loaded", (& $has "RebootyMcRealmface $([regex]::Escape($Version)) loaded")),
  @("status.json written and parses ($stErr)", [bool]$st),
  @("status: schema 1, source RebootyMcRealmface, beat 5 s", ($st -and $st.schema -eq 1 -and $st.source -eq 'RebootyMcRealmface' -and $st.beatSec -eq 5)),
  @("status: the realm 'Rebooty Smoke', active, 0 players, who = []", ($sv -and $sv.name -eq 'Rebooty Smoke' -and $sv.state -eq 'active' -and $sv.players -eq 0 -and @($sv.who).Count -eq 0)),
  @("status: uptime $($sv.upH) h, memory $($sv.memGB) GB, peak $($sv.memPeakGB) GB are real numbers", ($sv -and $sv.upH -ge 0 -and $sv.upH -lt 1 -and $sv.memGB -gt 0.2 -and $sv.memGB -lt 64 -and $sv.memPeakGB -ge $sv.memGB)),
  @("status: restarter verdict '$($sv.verdict)'", ($sv -and $sv.verdict -match '^not due: up ')),
  @("status: limits upH 12, idleMin 30", ($st -and $st.limits.upH -eq 12 -and $st.limits.idleMin -eq 30)),
  @('Steam rules: the mod looked for SteamGameServer.SetKeyValue (A2S itself NOT ASSESSED here)', (& $has '\[Steam\] (server rules will be published|SteamGameServer\.SetKeyValue not found)')),
  @('request taken: restart-request.txt deleted', -not (Test-Path "$Folder\restart-request.txt")),
  @('log: RESTARTING: requested by the admin', (& $has 'RESTARTING: requested by the admin')),
  @('9L: everyone told in the admin''s language (WarningLanguage = German)', (& $has '\[Told everyone\] Der Server startet jetzt neu')),
  @('9L: no English text sent while German is set', -not (& $has '\[Told everyone\] Server restarting now')),
  @('log: world saved', (& $has '\[Restarter\] world saved')),
  @("a finished world save (_main.N.ok) after the request ($(if ($db) { $db.LastWriteTime.ToString('HH:mm:ss') } else { 'none' }) vs request $($requestAt.ToString('HH:mm:ss')))", ($db -and $db.LastWriteTime -ge $requestAt.AddSeconds(-1))),
  @("the server quit by itself within 90 s", $quitBySelf),
  @("exit code $code = the configured $ExitWanted", ($code -eq $ExitWanted)),
  @("last status says deactivating, restarting now ($($statusAfter.servers[0].state): $($statusAfter.servers[0].verdict))", ($statusAfter -and $statusAfter.servers[0].state -eq 'deactivating' -and $statusAfter.servers[0].verdict -match '^restarting now: requested')),
  @("0 error / exception lines naming the mod ($($errs.Count); $($allErrs.Count - $errs.Count) other)", ($errs.Count -eq 0)),
  @("registry $RegKey exactly as before", $regRestored),
  @("registry: no player setting written ($(if ($regForeign.Count) { $regForeign -join ', ' } else { 'only Unity session bookkeeping' }))", ($regForeign.Count -eq 0))
)
$nf = 0
foreach ($c in $checks) { if (-not $c[1]) { $nf++ }; Write-Output ("{0}  {1}" -f $(if ($c[1]) { 'PASS' } else { 'FAIL' }), $c[0]) }
$v = if ($why) { 'NOT ASSESSED' } elseif ($nf -gt 0) { 'FAIL' } else { 'PASS' }
Write-Output "==== VERDICT: $v  ($nf failed of $($checks.Count) checks; ready=$ready)"
if ($why) { Write-Output "     not assessed because: $why" }
Write-Output '     not covered: a player joining (warnings on screen), A2S_RULES on the wire, a host that restarts the process'
Write-Output "all output: $Out"
exit $(switch ($v) { 'PASS' { 0 } 'FAIL' { 1 } default { 4 } })
