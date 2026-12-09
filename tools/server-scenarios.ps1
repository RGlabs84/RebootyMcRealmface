# server-scenarios.ps1 : RebootyMcRealmface's restarter rules on a real Windows dedicated server, one fresh boot per scenario.
# Built from tools/server-smoke.ps1 (itself AwayFromHome's). No client joins: these are the rules that need nobody online.
#
# ALWAYS through the gate (one server at a time, about 15 minutes):
#   powershell -NoProfile -ExecutionPolicy Bypass -File $env:USERPROFILE\valheim-testbed\heavy.ps1 6G rebooty-scenarios <this file>
#
#   uptime   MaxUptimeHours 0.02 (72 s), empty, EmptyMinutes 0  -> restarts by itself, reason "up ...", exit code 3
#   memory   MaxMemoryGB 0.5, no uptime rule                      -> restarts by itself, reason "using ... GB"
#   empty    MaxUptimeHours 0.01, EmptyMinutes 2                  -> verdict "due (...), empty for N of 2 min" first; restarts only after 2 min
#   daily    DailyTimes = now + 3 min, nobody on                  -> planned, and done at once because nobody is on
#   guard    MaxUptimeHours 0.005, MinUptimeMinutes 2             -> no restart for 2 min ("not due" verdicts), then restarts
#   a2s      restarter off                                        -> the Steam query port answers with the mod's rb_* rules
# Not here (need a player on): the warnings on screen, a planned restart waiting for warnings, restart-cancel.txt, the player list.
# Exit 0 PASS, 1 FAIL, 4 NOT ASSESSED, 2/3 could not run.
param([string[]]$Only = @())
$ErrorActionPreference = 'Stop'
$Mod = (Resolve-Path "$PSScriptRoot\..").Path
$LT = (Resolve-Path "$Mod\..\libs-Tools").Path
$Steam = 'C:\Program Files (x86)\Steam\steamapps\common\Valheim dedicated server'
$Base = "$env:USERPROFILE\valheim-testbed\autotest-rebooty"
$Game = "$Base\server-game"
$Pack = "$Base\pack\BepInExPack_Valheim"
$Dll = "$Mod\HexiumDist\plugins\RebootyMcRealmface.dll"   # the packaged DLL: test the build you ship
$Run = "$Base\scenarios-" + (Get-Date -Format 'yyyyMMdd-HHmmss')
$Sha = (Get-FileHash $Dll).Hash.ToLower()
$Exit = 3

foreach ($f in @($Dll, "$LT\denikson-BepInExPack_Valheim-5.4.2360.zip", "$Steam\valheim_server.exe")) { if (-not (Test-Path $f)) { Write-Output "scenarios: missing $f"; exit 2 } }
if (@(Get-Process valheim_server -ErrorAction SilentlyContinue).Count -gt 0) { Write-Output 'scenarios: a valheim_server is already running: not starting'; exit 3 }
New-Item -ItemType Directory -Force $Run | Out-Null
robocopy $Steam $Game /MIR /XD BepInEx /XF winhttp.dll doorstop_config.ini /R:2 /W:5 /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { Write-Output "scenarios: copying the server failed (robocopy $LASTEXITCODE)"; exit 2 }
if (-not (Test-Path $Pack)) { Expand-Archive "$LT\denikson-BepInExPack_Valheim-5.4.2360.zip" (Split-Path $Pack) -Force }
Copy-Item "$Pack\winhttp.dll", "$Pack\doorstop_config.ini" $Game -Force
$RegKey = 'HKCU\Software\IronGate'
cmd /c "reg export `"$RegKey`" `"$Run\registry-before.reg`" /y >nul 2>&1"
$utf8 = New-Object System.Text.UTF8Encoding($false)
"date $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); RebootyMcRealmface DLL sha256 $Sha" | Tee-Object "$Run\run-info.txt"

$results = New-Object System.Collections.Generic.List[string]
function Note($ok, $text) { $line = '{0}  {1}' -f $(if ($ok) { 'PASS' } else { 'FAIL' }), $text; $results.Add($line); Write-Output $line }
function NotA($text) { $line = "NOT ASSESSED  $text"; $results.Add($line); Write-Output $line }

function Start-Scenario($name, $cfg, [string[]]$Extra = @('-public', '0')) {
  $out = "$Run\$name"; $prof = "$out\profile"
  foreach ($d in 'BepInEx\plugins\Wubarrk-RebootyMcRealmface', 'BepInEx\patchers', 'BepInEx\config') { New-Item -ItemType Directory -Force "$prof\$d" | Out-Null }
  Copy-Item "$Pack\BepInEx\core" "$prof\BepInEx\" -Recurse
  Copy-Item "$Pack\BepInEx\config\BepInEx.cfg" "$prof\BepInEx\config\"
  Copy-Item $Dll, ($Dll -replace '\.dll$', '.pdb') "$prof\BepInEx\plugins\Wubarrk-RebootyMcRealmface\"
  [IO.File]::WriteAllText("$prof\BepInEx\config\wubarrk.rebootymcrealmface.cfg", "[1 - General]`nServerName = Rebooty $name`n[2 - Status]`nStatusIntervalSeconds = 5`n" + $cfg, $utf8)
  $used = @(Get-NetUDPEndpoint -ErrorAction SilentlyContinue | ForEach-Object LocalPort)
  $port = @(2584, 2586, 2588, 2590) | Where-Object { $used -notcontains $_ -and $used -notcontains ($_ + 1) } | Select-Object -First 1
  $env:SteamAppId = '892970'
  $p = Start-Process -FilePath "$Game\valheim_server.exe" -WorkingDirectory $Game -PassThru -WindowStyle Hidden -ArgumentList (@(
    '--doorstop-enabled', 'true', '--doorstop-target-assembly', "`"$prof\BepInEx\core\BepInEx.Preloader.dll`"",
    '-nographics', '-batchmode', '-name', "Rebooty$name", '-port', "$port", '-world', "Rebooty$name", '-password', 'rebooty1234') + $Extra + @(
    '-savedir', "`"$out\saves`"", '-logFile', "`"$out\console.log`""))
  $null = $p.Handle
  $t0 = Get-Date
  while (-not $p.HasExited -and ((Get-Date) - $t0).TotalSeconds -lt 240) {
    Start-Sleep -Seconds 3
    if (Select-String -Path "$out\console.log" -Pattern 'Game server connected|Done generating locations|Opened Steam server' -Quiet -ErrorAction SilentlyContinue) { break }
  }
  return [pscustomobject]@{ Name = $name; P = $p; Out = $out; Prof = $prof; Log = "$prof\BepInEx\LogOutput.log"; Status = "$prof\BepInEx\config\RebootyMcRealmface\status.json"; Folder = "$prof\BepInEx\config\RebootyMcRealmface"; Port = $port; Up = (-not $p.HasExited) }
}
function Lines($s) { if (Test-Path $s.Log) { Get-Content $s.Log -Encoding utf8 } else { @() } }
function Has($s, $rx) { @(Lines $s | Where-Object { $_ -match $rx }).Count -gt 0 }
function Status($s) { try { (Get-Content $s.Status -Raw -Encoding utf8 | ConvertFrom-Json).servers[0] } catch { $null } }
function Stop-Scenario($s) {
  if (-not $s.P.HasExited) { [IO.File]::WriteAllText("$($s.Folder)\restart-request.txt", '0', $utf8); if (-not $s.P.WaitForExit(60000)) { Stop-Process -Id $s.P.Id -Force; Start-Sleep 3 } }
  Remove-Item Env:\SteamAppId -ErrorAction SilentlyContinue
}
function Wait-Exit($s, $sec) { $s.P.WaitForExit($sec * 1000) }
function Errors($s) { @(Lines $s | Where-Object { $_ -match '\[(Error|Fatal)|Exception' -and $_ -match 'RebootyMcRealmface|Restarter|StatusFile|SteamRules' }).Count }
function Want($name) { $list = @($Only | ForEach-Object { $_ -split ',' } | Where-Object { $_ }); $list.Count -eq 0 -or $list -contains $name }   # -Only a,b arrives as one string through -File

# ---- uptime
if (Want 'uptime') {
  $s = Start-Scenario 'uptime' "[3 - Restarter]`nRestarterEnabled = true`nMaxUptimeHours = 0.02`nEmptyMinutes = 0`nMinUptimeMinutes = 0`nExitCode = $Exit`n"
  if (-not $s.Up) { NotA 'uptime: the server never came up' } else {
    $quit = Wait-Exit $s 180
    Note ($quit -and $s.P.ExitCode -eq $Exit) "uptime: the server restarted itself within 180 s (exit $($s.P.ExitCode))"
    Note (Has $s 'RESTARTING: up 0\.\d h, empty for') 'uptime: the reason was the uptime rule ("RESTARTING: up ..., empty for ...")'
    Note (Has $s '\[Restarter\] world saved') 'uptime: the world was saved first'
    Note ((Errors $s) -eq 0) "uptime: 0 error lines naming the mod"
  }
  Stop-Scenario $s
}

# ---- memory
if (Want 'memory') {
  $s = Start-Scenario 'memory' "[3 - Restarter]`nRestarterEnabled = true`nMaxUptimeHours = 0`nMaxMemoryGB = 0.5`nMemoryMinUptimeHours = 0`nEmptyMinutes = 0`nMinUptimeMinutes = 0`nExitCode = $Exit`n"
  if (-not $s.Up) { NotA 'memory: the server never came up' } else {
    $quit = Wait-Exit $s 120
    Note ($quit -and $s.P.ExitCode -eq $Exit) "memory: the server restarted itself within 120 s (exit $($s.P.ExitCode))"
    Note (Has $s 'RESTARTING: using \d+\.\d GB, empty for') 'memory: the reason was the memory rule ("RESTARTING: using ... GB")'
  }
  Stop-Scenario $s
}

# ---- empty wait
if (Want 'empty') {
  $s = Start-Scenario 'empty' "[3 - Restarter]`nRestarterEnabled = true`nMaxUptimeHours = 0.01`nOnlyWhenEmpty = true`nEmptyMinutes = 2`nMinUptimeMinutes = 0`nExitCode = $Exit`n"
  if (-not $s.Up) { NotA 'empty: the server never came up' } else {
    $seen = $null; $t0 = Get-Date
    while (-not $s.P.HasExited -and ((Get-Date) - $t0).TotalSeconds -lt 200) { Start-Sleep 5; $v = (Status $s).verdict; if ($v -match '^due \(up .*\), empty for \d+ of 2 min') { $seen = $v } }
    $loaded = (Get-Item $s.Log).CreationTime
    $quitAfter = if ($s.P.HasExited) { ((Get-Date) - $loaded).TotalSeconds } else { -1 }
    Note ([bool]$seen) "empty: the status showed the empty countdown ('$seen')"
    Note ($s.P.HasExited -and $s.P.ExitCode -eq $Exit) "empty: then it restarted itself (exit $($s.P.ExitCode))"
    Note (Has $s 'RESTARTING: up 0\.\d h, empty for [2-9] min') 'empty: only after 2 or more minutes empty ("empty for N min", N >= 2)'
  }
  Stop-Scenario $s
}

# ---- daily
if (Want 'daily') {
  $at = (Get-Date).AddMinutes(3).ToString('HH:mm')
  $s = Start-Scenario 'daily' "[3 - Restarter]`nRestarterEnabled = true`nMaxUptimeHours = 0`nDailyTimes = $at`nWarnMinutes = 10,5,1`nMinUptimeMinutes = 0`nExitCode = $Exit`n"
  if (-not $s.Up) { NotA 'daily: the server never came up' } else {
    $quit = Wait-Exit $s 120
    Note ($quit -and $s.P.ExitCode -eq $Exit) "daily: a DailyTimes restart ($at) inside the warning lead was done (exit $($s.P.ExitCode))"
    Note (Has $s "restart planned at .*: daily restart at $([regex]::Escape($at))") "daily: it was planned for $at first"
    Note (Has $s "RESTARTING: daily restart at $([regex]::Escape($at)) \(nobody online\)") 'daily: and done at once because nobody was on'
  }
  Stop-Scenario $s
}

# ---- guard
if (Want 'guard') {
  $s = Start-Scenario 'guard' "[3 - Restarter]`nRestarterEnabled = true`nMaxUptimeHours = 0.005`nEmptyMinutes = 0`nMinUptimeMinutes = 2`nExitCode = $Exit`n"
  if (-not $s.Up) { NotA 'guard: the server never came up' } else {
    $loaded = (Get-Item $s.Log).CreationTime
    $early = $s.P.WaitForExit([int][Math]::Max(1000, (100 - ((Get-Date) - $loaded).TotalSeconds) * 1000))
    $v = (Status $s).verdict
    Note (-not $early) "guard: no restart in the first 100 s although the uptime rule was due ('$v')"
    Note ($v -match '^not due') "guard: the status said 'not due' while the guard held"
    $quit = Wait-Exit $s 150
    $after = ((Get-Date) - $loaded).TotalSeconds
    Note ($quit -and $s.P.ExitCode -eq $Exit) "guard: it restarted once the 2 minutes had passed (about $([int]$after) s after load, exit $($s.P.ExitCode))"
  }
  Stop-Scenario $s
}

# ---- a2s
if (Want 'a2s') {
  $s = Start-Scenario 'a2s' "[3 - Restarter]`nRestarterEnabled = false`nExitCode = $Exit`n"
  if (-not $s.Up) { NotA 'a2s: the server never came up' } else {
    Start-Sleep 25
    # the query port is the game port + 1 (SteamManager.Awake); a -public 0 server may answer only on the machine's own address,
    # so every combination is asked before anything is concluded (first run, 2026-12-08: 127.0.0.1:port+1 timed out)
    $lan = @(Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue | Where-Object { $_.IPAddress -notmatch '^(127\.|169\.254\.)' -and $_.PrefixOrigin -ne 'WellKnown' } | Select-Object -ExpandProperty IPAddress)
    $probe = @(); $answered = $null
    foreach ($h in @('127.0.0.1') + $lan) { foreach ($q in @(($s.Port + 1), $s.Port)) {
      if ($answered) { continue }
      $r = @(python -I "$Mod\tools\a2s_probe.py" $h $q 2>&1)
      Write-Output "      asked port $q on $(if ($h -eq '127.0.0.1') { 'localhost' } else { 'the LAN address' }): $(($r | Select-Object -First 1))"
      if ($r -match '^PASS  a2s info') { $answered = $q; $probe = $r }
    } }
    $probe | ForEach-Object { Write-Output "      $_" }
    $rules = @($probe | Where-Object { $_ -match '^PASS  a2s rule' }).Count
    if (-not $answered) {
      NotA "a2s: no A2S answer on localhost or the LAN address, ports $($s.Port + 1) and $($s.Port), from a -public 0 test server (the log says 'Steam game server initialized'). Whether a public server answers is not shown: needs a public test or the owner's own server"
    } else {
      Note $true "a2s: the query port $answered answered A2S_INFO"
      Note ($rules -eq 5) "a2s: the mod's Steam rules are on the wire ($rules of 5: rb_up, rb_mem, rb_n, rb_rs, rb_v)"
    }
  }
  Stop-Scenario $s
}

# ---- public: a -public 1 server (passworded, a few minutes) answers Steam queries; are the mod's rules on the wire?
$App = [IO.Path]::GetFullPath("$Mod\..\..\WatchyMcRealmface\app\bin\Release\net8.0-windows\win-x64\publish\WatchyMcRealmface.exe")   # the widget repo beside ValheimMods
function App-Check($name, $realm, [string[]]$more = @()) {
  $set = "$Run\$name-watchy-settings.json"; $res = "$Run\$name-watchy-check.txt"
  [IO.File]::WriteAllText($set, (@{ BeatSec = 10; Realms = @($realm) } | ConvertTo-Json -Depth 4), $utf8)
  $p = Start-Process $App -ArgumentList (@('--check-sources', "`"$set`"", "`"$res`"") + $more) -PassThru -Wait
  $lines = if (Test-Path $res) { @(Get-Content $res -Encoding utf8) } else { @("FAIL  no output (exit $($p.ExitCode))") }
  $lines | ForEach-Object { Write-Output "      watchy: $_" }
  return $lines
}
if (Want 'public') {
  $s = Start-Scenario 'public' "[3 - Restarter]`nRestarterEnabled = false`nExitCode = $Exit`n" @('-public', '1')
  if (-not $s.Up) { NotA 'public: the server never came up' } else {
    Start-Sleep 25
    $probe = @(python -I "$Mod\tools\a2s_probe.py" 127.0.0.1 ($s.Port + 1) 2>&1); $probe | ForEach-Object { Write-Output "      $_" }
    $info = @($probe | Where-Object { $_ -match '^PASS  a2s info' }).Count -eq 1
    $rules = @($probe | Where-Object { $_ -match '^PASS  a2s rule' }).Count
    if (-not $info) { NotA "public: even a -public 1 server answered no A2S query on localhost" } else {
      Note $true 'public: a -public 1 server answered A2S_INFO'
      Note ($rules -eq 5) "public: the mod's Steam rules are on the wire ($rules of 5: rb_up, rb_mem, rb_n, rb_rs, rb_v)"
      $w = App-Check 'public' @{ Kind = 'a2s'; Name = 'Rebooty public'; Address = "127.0.0.1:$($s.Port + 1)" }
      Note (@($w | Where-Object { $_ -match '^PASS  a2s .*state active.*upH \d' }).Count -eq 1) 'public: Watchy McRealmface reads the realm and the mod''s uptime from the Steam query'
    }
  }
  Stop-Scenario $s
}

# ---- crossplay: a -crossplay server (PlayFab): no Steam query, but the status file and a request still work
if (Want 'crossplay') {
  $s = Start-Scenario 'crossplay' "[3 - Restarter]`nRestarterEnabled = false`nExitCode = $Exit`n" @('-public', '0', '-crossplay')
  if (-not $s.Up) { NotA 'crossplay: the server never came up' } else {
    Start-Sleep 25
    $cross = Has $s 'PlayFab|playfab'
    $st = Status $s
    Note ($st -and $st.state -eq 'active' -and $st.upH -ge 0) "crossplay: status.json is written on a crossplay server ($(if ($cross) { 'PlayFab seen in the log' } else { 'no PlayFab line seen' }))"
    $probe = @(python -I "$Mod\tools\a2s_probe.py" 127.0.0.1 ($s.Port + 1) 2>&1)
    Write-Output "      a2s on crossplay: $(($probe | Select-Object -First 1))"
    [IO.File]::WriteAllText("$($s.Folder)\restart-request.txt", '0', $utf8)
    $quit = Wait-Exit $s 60
    Note ($quit -and $s.P.ExitCode -eq $Exit -and (Has $s 'RESTARTING: requested by the admin')) "crossplay: a request restarts a crossplay server (exit $($s.P.ExitCode))"
  }
  Stop-Scenario $s
}

# ---- ftp: Watchy McRealmface reads the status over FTP and sends a restart request, through a throwaway FTP server
if (Want 'ftp') {
  $FtpPy = if ($env:REBOOTY_FTP_PYTHON) { $env:REBOOTY_FTP_PYTHON } else { "$env:TEMP\rebooty-ftp-venv\Scripts\python.exe" }   # a throwaway venv with pyftpdlib, made for the test
  if (-not (Test-Path $FtpPy) -or -not (Test-Path $App)) { NotA 'ftp: the throwaway FTP server or the app is missing' } else {
    $s = Start-Scenario 'ftp' "[3 - Restarter]`nRestarterEnabled = false`nExitCode = $Exit`n"
    if (-not $s.Up) { NotA 'ftp: the server never came up' } else {
      $ftp = Start-Process $FtpPy -ArgumentList @('-I', "`"$Mod\tools\ftp_temp.py`"", "`"$($s.Prof)`"", '2121', 'rebooty', 'ftptest2121') -PassThru -WindowStyle Hidden
      Start-Sleep 12
      $realm = @{ Kind = 'ftp'; Name = 'Rebooty over FTP'; Address = '127.0.0.1:2121'; User = 'rebooty'; Password = 'ftptest2121'; Path = '/BepInEx/config/RebootyMcRealmface/status.json'; Tls = $false }
      $w = App-Check 'ftp' $realm @('--request-restart', '0')
      Note (@($w | Where-Object { $_ -match "^PASS  ftp .*name 'Rebooty over FTP', state active" }).Count -eq 1) 'ftp: Watchy McRealmface reads the status file over FTP'
      Note (@($w | Where-Object { $_ -match '^PASS  ftp .*restart request for 0 min sent' }).Count -eq 1) 'ftp: it sends restart-request.txt over FTP'
      $quit = Wait-Exit $s 60
      Note ($quit -and $s.P.ExitCode -eq $Exit -and (Has $s 'RESTARTING: requested by the admin')) "ftp: the server restarts on the request sent over FTP (exit $($s.P.ExitCode))"
      Stop-Process -Id $ftp.Id -Force -ErrorAction SilentlyContinue
    }
    Stop-Scenario $s
  }
}

cmd /c "reg export `"$RegKey`" `"$Run\registry-after.reg`" /y >nul 2>&1"
if (Compare-Object (Get-Content "$Run\registry-before.reg") (Get-Content "$Run\registry-after.reg")) { cmd /c "reg delete `"$RegKey`" /f >nul 2>&1"; cmd /c "reg import `"$Run\registry-before.reg`" >nul 2>&1" }
cmd /c "reg export `"$RegKey`" `"$Run\registry-restored.reg`" /y >nul 2>&1"
$restored = -not (Compare-Object (Get-Content "$Run\registry-before.reg") (Get-Content "$Run\registry-restored.reg"))
Note $restored "registry $RegKey exactly as before"

$fail = @($results | Where-Object { $_ -like 'FAIL*' }).Count; $na = @($results | Where-Object { $_ -like 'NOT ASSESSED*' }).Count
$v = if ($fail) { 'FAIL' } elseif ($na) { 'NOT ASSESSED' } else { 'PASS' }
[IO.File]::WriteAllLines("$Run\results.txt", [string[]]$results, $utf8)   # no byte-order mark: the design check reads line 1
Write-Output "==== VERDICT: $v  ($fail failed, $na not assessed, of $($results.Count) checks; DLL $($Sha.Substring(0,12)))"
Write-Output "results: $Run\results.txt"
exit $(switch ($v) { 'PASS' { 0 } 'FAIL' { 1 } default { 4 } })
