from concurrent.futures import ThreadPoolExecutor
import requests
def meta(i):
 r=requests.get('https://data.cityofnewyork.us/api/views/'+i+'.json')
 print(i,r.status_code,r.text[:100])
 if r.ok: print(i,r.json()['name'],[c['fieldName'] for c in r.json()['columns']][:40])
list(ThreadPoolExecutor(5).map(meta,'5zhs-2jue inkn-q76z 59xk-wagz en8v-6sti rihv-pxyf tnru-abg2'.split()))
