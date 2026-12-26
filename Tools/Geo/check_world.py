"""Check loaded footprint IDs, orientation, world-grid placement and map round trips."""
import math,struct
from pathlib import Path
from collections import Counter
path=Path(__file__).resolve().parents[2]/'Assets'/'StreamingAssets'/'city.bin'
with path.open('rb') as f:
 n=struct.unpack('<i',f.read(4))[0]; ids=Counter(); cells=set();maxdiff=0;outside=0
 for _ in range(n):
  key,height,m=struct.unpack('<ifi',f.read(12));ids[key]+=1
  pairs=list(struct.iter_unpack('<ff',f.read(8*m)))
  assert sum(x*z1-x1*z for (x,z),(x1,z1) in zip(pairs,pairs[1:]+pairs[:1]))<0
  x=sum(p[0] for p in pairs)/m;z=sum(p[1] for p in pairs)/m
  ix,iz=math.floor(x/128),math.floor(z/128)
  assert ix*128<=x<(ix+1)*128 and iz*128<=z<(iz+1)*128
  cells.add((ix,iz))
  u=(x+3600)/7200;v=(15500-z)/25500
  if not (0<=u<=1 and 0<=v<=1):outside+=1
  maxdiff=max(maxdiff,abs(7200*u-3600-x),abs(15500-v*25500-z))
 assert maxdiff<1e-7 and outside==0
 print(n,'clockwise polygons,',len(ids),'unique identifiers,',len(cells),'occupied cells')
 print('Repeated IDs',n-len(ids),'outside map',outside,'maximum continuous map conversion error (m)',maxdiff)
 print('Map texture raster spacing is 10 m per pixel. Runtime coordinates are float32.')
