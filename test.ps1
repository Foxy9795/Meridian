param([string]$which="range")
$mode=switch ($which) {"blackout" {"-verify -story"} "clip" {"-verify -clip"} "range" {"-verify -lab"} "journey" {"-journey"} default {"-verify"}}
$p=Start-Process "$PWD\Build\Meridian.exe" -WindowStyle Normal -ArgumentList "$mode -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -logFile `"$PWD\$which.log`"" -PassThru
$mem=New-Object System.Collections.Generic.List[string]
$mem.Add("seconds,workingSetMiB,privateMiB")
$timer=[Diagnostics.Stopwatch]::StartNew()
while(!$p.HasExited){
 $p.Refresh()
 $mem.Add(("{0:F1},{1:F1},{2:F1}" -f $timer.Elapsed.TotalSeconds,($p.WorkingSet64/1MB),($p.PrivateMemorySize64/1MB)))
 Start-Sleep -Milliseconds 500
}
$mem|Set-Content "Evidence/$which-memory.csv"


