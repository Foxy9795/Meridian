import requests,json,pathlib,concurrent.futures
P=pathlib.Path(__file__).parent
sets=[('roads','inkn-q76z',"boroughcode='1'"),('land','gthc-hcne','borocode=1'),('parks','enfh-gkve',"borough='M'")]
def get(v):
 name,id,where=v; out=P/(name+'.part')
 with out.open('w',encoding='utf8') as f:
  off=0
  while True:
   r=requests.get('https://data.cityofnewyork.us/resource/'+id+'.json',params={'$where':where,'$limit':5000,'$offset':off,'$order':':id'},timeout=120);r.raise_for_status(); rows=r.json()
   for row in rows:f.write(json.dumps(row,separators=(',',':'))+'\n')
   off+=len(rows);print(name,off,flush=True)
   if len(rows)<5000:break
 out.replace(P/(name+'.jsonl'))
with concurrent.futures.ThreadPoolExecutor(3) as e:list(e.map(get,sets))
