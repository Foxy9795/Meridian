import requests, json, pathlib
base=pathlib.Path(__file__).parent
sets=[('buildings','5zhs-2jue',"bin >= 1000000 and bin < 2000000"),('roads','inkn-q76z',"boroughcode='1'"),('land','gthc-hcne',"borocode=1"),('parks','enfh-gkve',"borough='M'")]
for name,id,where in sets:
 out=base/(name+'.jsonl')
 with out.open('w',encoding='utf8') as f:
  offset=0
  while True:
   r=requests.get('https://data.cityofnewyork.us/resource/'+id+'.json',params={'$where':where,'$limit':1000,'$offset':offset,'$order':':id'},timeout=90);r.raise_for_status(); rows=r.json()
   for row in rows:f.write(json.dumps(row,separators=(',',':'))+'\n')
   offset+=len(rows); print(name,offset,flush=True)
   if len(rows)<1000:break

