import json, math, struct, pathlib, sys
sys.path.insert(0,str(pathlib.Path(__file__).parent/'vendor'))
import numpy as np, mapbox_earcut as ear
from PIL import Image, ImageDraw
P=pathlib.Path(__file__).parent; out=P.parent.parent/'Assets'/'StreamingAssets';out.mkdir(parents=True,exist_ok=True)
a=math.radians(29); c=math.cos(a);s=math.sin(a)
def pt(p):
 e=(p[0]+73.98513)*111320*math.cos(math.radians(40.758));n=(p[1]-40.758)*111132
 return (e*c-n*s,e*s+n*c)
def rows(name):
 with (P/(name+'.jsonl')).open(encoding='utf8') as f:
  for line in f:yield json.loads(line)
def packpoints(f,points):
 for x,z in points:f.write(struct.pack('<ff',x,z))
def poly_mesh(name,geomkey):
 vs=[];ix=[]
 for row in rows(name):
  for polygon in row[geomkey]['coordinates']:
   rings=[]
   for ring in polygon:
    points=[pt(p) for p in ring[:-1]]
    if len(points)>=3:rings.append(points)
   if not rings:continue
   flat=[tuple(map(float, np.float32(p))) for ring in rings for p in ring];ends=np.cumsum([len(r) for r in rings],dtype=np.uint32)
   try: tris=ear.triangulate_float64(np.array(flat,dtype=np.float64),ends)
   except Exception:continue
   base=len(vs);vs.extend(flat)
   for i in range(0,len(tris),3):
    t=[int(v) for v in tris[i:i+3]];p,q,r=[flat[k] for k in t]
    if (q[0]-p[0])*(r[1]-p[1])-(q[1]-p[1])*(r[0]-p[0])>0:t[1],t[2]=t[2],t[1]
    ix.extend(base+k for k in t)
 return vs,ix
land=poly_mesh('land','the_geom'); parks=poly_mesh('parks','multipolygon')
with (out/'city.bin').open('wb') as f:
 f.write(struct.pack('<i',0)); bc=0
 for row in rows('buildings'):
  h=max(3,min(500,float(row.get('height_roof') or 30)*.3048))
  for polygon in row['the_geom']['coordinates']:
   ps=[pt(p) for p in polygon[0][:-1]]
   if len(ps)<3:continue
   area=sum(ps[i][0]*ps[(i+1)%len(ps)][1]-ps[(i+1)%len(ps)][0]*ps[i][1] for i in range(len(ps)))
   if area>0:ps.reverse()
   f.write(struct.pack('<ifi',int(row.get('doitt_id') or bc),h,len(ps)));packpoints(f,ps);bc+=1
 f.write(struct.pack('<i',0)); rcpos=f.tell()-4;rc=0
 for row in rows('roads'):
  for line in row['the_geom']['coordinates']:
   ps=[pt(p) for p in line]
   if len(ps)<2:continue
   width=max(2,min(80,float(row.get('streetwidth') or 30)*.3048));f.write(struct.pack('<fi',width,len(ps)));packpoints(f,ps);rc+=1
 for vs,ix in (land,parks):
  f.write(struct.pack('<i',len(vs)));packpoints(f,vs);f.write(struct.pack('<i',len(ix)));f.write(struct.pack('<%di'%len(ix),*ix))
 f.seek(0);f.write(struct.pack('<i',bc));f.seek(rcpos);f.write(struct.pack('<i',rc))
print('counts',bc,rc,[(len(v),len(i)) for v,i in (land,parks)])
# Map orientation matches local +z up.
W,H=720,2550; xmin,xmax=-3600,3600;zmin,zmax=-10000,15500
im=Image.new('RGB',(W,H),(35,68,79));d=ImageDraw.Draw(im)
def pixel(p):return ((p[0]-xmin)/(xmax-xmin)*W,(zmax-p[1])/(zmax-zmin)*H)
for (vs,ix),color in [(land,(148,157,133)),(parks,(75,120,78))]:
 for i in range(0,len(ix),3):d.polygon([pixel(vs[j]) for j in ix[i:i+3]],fill=color)
for row in rows('roads'):
 for line in row['the_geom']['coordinates']:
  if len(line)>1:d.line([pixel(pt(p)) for p in line],fill=(201,196,173),width=1)
im.save(out/'map.png')
print('extent',min(x for x,z in land[0]),max(x for x,z in land[0]),min(z for x,z in land[0]),max(z for x,z in land[0]))


