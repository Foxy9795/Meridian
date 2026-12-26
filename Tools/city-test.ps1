param([int]$editorId)
if($editorId){Wait-Process -Id $editorId -ErrorAction SilentlyContinue}
if(!(Select-String -Path forge.log -Quiet -Pattern "Build completed Succeeded")){exit 1}
./test.ps1 city
Copy-Item city.log Evidence/city/player.txt -Force
python Tools/report.py
python Tools/audit.py
