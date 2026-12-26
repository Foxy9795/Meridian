from pathlib import Path
import concurrent.futures,requests,hashlib
root=Path(__file__).resolve().parents[1]
assets={'Brick':'brick_wall_003','Stone':'brushed_concrete_03','Road':'asphalt_02','Pavement':'concrete_pavement','Park':'grass_path_2','Sky':'kloofendal_38d_partly_cloudy_puresky'}
def get(url):
 r=requests.get(url,headers={'User-Agent':'Meridian offline research project/1.0'},timeout=50)
 r.raise_for_status()
 return r
def acquire(item):
 key,slug=item
 try:
  f=get('https://api.polyhaven.com/files/'+slug).json()
  parts={'Sky':f['tonemapped']} if key=='Sky' else {key:f['Diffuse']}
  if key in ['Road','Pavement','Park'] and 'nor_gl' in f:parts[key+'Normal']=f['nor_gl']
  for name,versions in parts.items():
   candidates=versions.get('2k' if key=='Sky' else '1k',versions.get('1k',{}))
   file=versions if 'url' in versions else candidates.get('jpg') or candidates.get('png') or candidates.get('jpeg')
   if not file:print(str(versions)[:350],flush=True);continue
   data=get(file['url']).content
   if 'md5' in file:assert hashlib.md5(data).hexdigest()==file['md5']
   path=root/'Assets'/'Resources'/(name+Path(file['url']).suffix)
   path.write_bytes(data)
   print(path.name,len(data),flush=True)
 except Exception as ex:print(key,ex,flush=True)
with concurrent.futures.ThreadPoolExecutor(3) as pool:list(pool.map(acquire,[(k,v) for k,v in assets.items() if not (root/"Assets"/"Resources"/(k+".jpg")).exists()]))

