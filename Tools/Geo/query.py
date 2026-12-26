import requests,concurrent.futures
def query(x):
 if '-' in x: 
  r=requests.get(f'https://data.cityofnewyork.us/resource/{x}.json?$limit=1')
  print(x,r.status_code,r.text[-1000:])
 else:
  r=requests.get('https://api.us.socrata.com/api/catalog',params={'domains':'data.cityofnewyork.us','q':x})
  print(x,[(i['resource']['id'],i['resource']['name']) for i in r.json()['results']][:8])
list(concurrent.futures.ThreadPoolExecutor(4).map(query,['5zhs-2jue','inkn-q76z','borough boundaries','parks properties']))
