param([int]$EditorProcess)
if($EditorProcess){Wait-Process -Id $EditorProcess -ErrorAction SilentlyContinue}
if(!(Select-String -Path forge.log -Quiet -Pattern "Build completed Succeeded")){exit 1}
foreach($scenario in "city","range","clip"){
 ./test.ps1 $scenario
 Copy-Item -LiteralPath "$scenario.log" -Destination "Evidence/$scenario/player.txt" -Force
 if(Select-String -Path "$scenario.log" -Quiet -Pattern "Exception:|Crash!!!"){exit 1}
}
python Tools/report.py
