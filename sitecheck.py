import struct,re
from shapely.geometry import Polygon,Point
f=open('Assets/StreamingAssets/city.bin','rb')
def n():return struct.unpack('<i',f.read(4))[0]
for width in [8,4]:
 for i in range(n()):
  f.read(width)
  f.read(8*n())
verts=list(struct.iter_unpack('ff',f.read(8*n())))
tri=list(struct.iter_unpack('iii',f.read(4*n())))
from shapely.ops import unary_union
land=unary_union([Polygon([verts[i] for i in t]) for t in tri])
from shapely.ops import nearest_points
for x,z in re.findall(r'new Vector3\((-?\d+),0,(-?\d+)\)',open("Assets/Blackout.cs").read())[:10]:
 p=Point(int(x),int(z))
 print(p,land.contains(p),nearest_points(p,land.buffer(-35))[1])

