param([string]$method="Forge.Build")
$editor="C:\Program Files\Unity\Hub\Editor\6000.6.4f1\Editor\Unity.exe"
$p=Start-Process $editor -WindowStyle Hidden -ArgumentList "-batchmode -nographics -quit -projectPath `"$PWD`" -logFile `"$PWD\forge.log`" -executeMethod $method" -PassThru -Wait
Get-Content forge.log | Select-String "error CS|Shader error|Exception:|Build completed|Aborting|FAILED" | Select-Object -First 20
exit $p.ExitCode
