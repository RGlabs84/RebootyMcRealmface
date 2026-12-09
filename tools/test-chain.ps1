# test-chain.ps1 : RebootyMcRealmface's test chain, in order (Order of Ops v1), each step its own gate job, stopping at the first that
# does not pass. Steps 8 (client) runs only because the owner approved full testing on 2026-12-08 ("approved for full testing using
# the queue"). Started plainly (not inside the gate); every step goes through heavy.ps1 with its own cap.
#   1 build  2 refcheck server  3 refcheck client  4 9L words  5 driver build  6 server smoke  7 server scenarios  8 client test  9 client test, shutdown
param([switch]$NoClient)
$Mod = (Resolve-Path "$PSScriptRoot\..").Path
$LT = (Resolve-Path "$Mod\..\libs-Tools").Path
$Gate = "$env:USERPROFILE\valheim-testbed\heavy.ps1"
$Dll = "$Mod\HexiumDist\plugins\RebootyMcRealmface.dll"
$Out = "$Mod\tools\gate"
New-Item -ItemType Directory -Force $Out | Out-Null
$verdicts = New-Object System.Collections.Generic.List[string]

function Step($n, $name, $cap, $label, [string[]]$cmd, [switch]$Capture) {
  Write-Host "==== step $n $name"
  $lines = & powershell -NoProfile -ExecutionPolicy Bypass -File $Gate $cap $label @cmd 2>&1 | Where-Object { $_ -notmatch '^heavy\.ps1: waiting' } | ForEach-Object { "$_" }
  $code = $LASTEXITCODE
  $lines | Select-Object -Last 40 | ForEach-Object { Write-Host $_ }   # Write-Host: only the exit code is the function's output
  if ($Capture) { $script:lastLines = $lines }
  $verdicts.Add(("step {0} {1}: exit {2}" -f $n, $name, $code))
  return $code
}
function Stop-Chain($n) { Write-Output "==== CHAIN stopped at step $n"; $verdicts; exit 1 }

if ((Step 1 'build' 4G rebooty-build @('dotnet', 'build', "$Mod\RebootyMcRealmface.csproj", '-c', 'Release', '--nologo')) -ne 0) { Stop-Chain 1 }
$sha = (Get-FileHash $Dll).Hash.ToLower(); $tag = $sha.Substring(0, 12)
Write-Output "DLL sha256 $sha"
if (Test-Path "$Mod\HexiumDist\plugins\RebootyMcRealmface.pdb") { python -I "$LT\pdb_match.py" $Dll }
$srv = 'C:\Program Files (x86)\Steam\steamapps\common\Valheim dedicated server\valheim_server_Data\Managed'
$cli = 'C:\Program Files (x86)\Steam\steamapps\common\Valheim\valheim_Data\Managed'
if ((Step 2 'refcheck server' 4G rebooty-refcheck-server @('dotnet', 'run', '--project', "$LT\refcheck", '-c', 'Release', '--', $Dll, '--refs', $srv, '--refs', $LT)) -ne 0) { Stop-Chain 2 }
if ((Step 3 'refcheck client' 4G rebooty-refcheck-client @('dotnet', 'run', '--project', "$LT\refcheck", '-c', 'Release', '--', $Dll, '--refs', $cli, '--refs', $LT)) -ne 0) { Stop-Chain 3 }
$c = Step 4 '9L words' 4G rebooty-words @('python', '-I', "$Mod\tools\check_words.py") -Capture
[IO.File]::WriteAllLines("$Out\step2b-words-dll-$tag.txt", [string[]]$script:lastLines, (New-Object System.Text.UTF8Encoding($false)))
if ($c -ne 0) { Stop-Chain 4 }
if ((Step 5 'driver build' 4G rebooty-driver-build @('dotnet', 'build', "$Mod\tools\rebooty-autotest\RebootyAutoTest.csproj", '-c', 'Release', '--nologo')) -ne 0) { Stop-Chain 5 }
$c = Step 6 'server smoke' 6G rebooty-server @('powershell', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "$Mod\tools\server-smoke.ps1") -Capture
[IO.File]::WriteAllLines("$Out\step3-smoke-dll-$tag.txt", [string[]]$script:lastLines, (New-Object System.Text.UTF8Encoding($false)))
if ($c -ne 0) { Stop-Chain 6 }
$c = Step 7 'server scenarios' 6G rebooty-scenarios @('powershell', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "$Mod\tools\server-scenarios.ps1") -Capture
[IO.File]::WriteAllLines("$Out\step3b-scenarios-dll-$tag.txt", [string[]]$script:lastLines, (New-Object System.Text.UTF8Encoding($false)))
if ($c -ne 0) { Stop-Chain 7 }
if (-not $NoClient) {
  $c = Step 8 'client test' 8G rebooty-client @('powershell', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "$Mod\tools\rebooty-autotest\run-client.ps1") -Capture
  [IO.File]::WriteAllLines("$Out\step4-client-dll-$tag.txt", [string[]]$script:lastLines, (New-Object System.Text.UTF8Encoding($false)))
  if ($c -ne 0) { Stop-Chain 8 }
  $c = Step 9 'client test, shutdown' 8G rebooty-client2 @('powershell', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "$Mod\tools\rebooty-autotest\run-client.ps1", '-End', 'shutdown') -Capture
  [IO.File]::WriteAllLines("$Out\step4b-client-shutdown-dll-$tag.txt", [string[]]$script:lastLines, (New-Object System.Text.UTF8Encoding($false)))
  if ($c -ne 0) { Stop-Chain 9 }
}
Write-Output "==== CHAIN: every step passed (DLL $tag)"
$verdicts
exit 0
