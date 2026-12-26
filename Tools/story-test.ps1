./forge.ps1
if(Select-String -Path forge.log -Quiet -Pattern 'Build completed Succeeded'){
 ./test.ps1 blackout
 Copy-Item blackout.log Evidence/blackout/player.txt -Force
}
