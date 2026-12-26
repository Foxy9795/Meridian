import requests,json,pathlib
p=pathlib.Path(__file__).parent/'buildings.jsonl'
with p.open(encoding='utf8') as f: offset=sum(1 for _ in f)
print('resume',offset,flush=True)
with p.open('a',encoding='utf8') as f:
 while True:
  r=requests.get('https://data.cityofnewyork.us/resource/5zhs-2jue.json',params={'$where':'bin >= 1000000 and bin < 2000000','$limit':5000,'$offset':offset,'$order':':id'},timeout=120);r.raise_for_status();rows=r.json()
  for row in rows:f.write(json.dumps(row,separators=(',',':'))+'\n')
  f.flush();offset+=len(rows);print(offset,flush=True)
  if len(rows)<5000:break
