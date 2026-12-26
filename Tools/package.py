"""Package the complete player with provenance and verify archive data."""
from pathlib import Path
import zipfile,hashlib
root=Path(__file__).resolve().parents[1]
out=root/'Delivery'
out.mkdir(exist_ok=True)
dest=out/'Meridian-Windows-x64.zip'
with zipfile.ZipFile(dest,'w',zipfile.ZIP_DEFLATED,compresslevel=3) as z:
 for p in sorted((root/'Build').rglob('*')):
  if p.is_file():z.write(p,'Meridian/'+p.relative_to(root/'Build').as_posix())
 for name in ('README.md','Docs/Assets.md','Docs/Geo.md','Docs/Checkpoint.md','Docs/Traversal.md','Evidence/Measurements.md','Evidence/Checks.md'):
  z.write(root/name,'Meridian/'+name)
with zipfile.ZipFile(dest) as z:
 assert z.testzip() is None
 for path in ('Meridian.exe','UnityPlayer.dll','Meridian_Data/StreamingAssets/city.bin','Meridian_Data/StreamingAssets/map.png','Meridian_Data/Managed/Assembly-CSharp.dll'):
  assert z.getinfo('Meridian/'+path).file_size>0
 print('Verified',len(z.namelist()),'entries',dest.stat().st_size,'bytes')
(out/'SHA256.txt').write_text(hashlib.sha256(dest.read_bytes()).hexdigest()+'  '+dest.name+'\n')
