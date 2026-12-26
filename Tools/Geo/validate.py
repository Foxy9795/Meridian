import struct, pathlib, math
p=pathlib.Path(__file__).parent.parent.parent/'Assets'/'StreamingAssets'/'city.bin'; data=p.read_bytes(); pos=0
def read(fmt):
 global pos
 s=struct.Struct('<'+fmt);v=s.unpack_from(data,pos);pos+=s.size;return v
bc,=read('i')
for _ in range(bc):
 id,h,n=read('ifi');assert 3<=n<100000 and math.isfinite(h) and h>0
 for k in range(n):assert all(map(math.isfinite,read('ff')))
rc,=read('i')
for _ in range(rc):
 w,n=read('fi');assert w>0 and 2<=n<100000
 for k in range(n):assert all(map(math.isfinite,read('ff')))
for label in ('land','parks'):
 n,=read('i');assert n>0
 for _ in range(n):assert all(map(math.isfinite,read('ff')))
 count,=read('i');assert count>0 and count%3==0
 for _ in range(count):
  i,=read('i');assert 0<=i<n
 print(label,n,count)
assert pos==len(data),(pos,len(data))
print('valid',bc,rc,len(data))
