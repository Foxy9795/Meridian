"""Inspect the in-player mix and check standalone run logs."""
from pathlib import Path
from array import array
import wave,math,csv
base=Path(__file__).resolve().parents[1]/'Evidence'
def measure(path):
 with wave.open(str(path),'rb') as w:
  assert w.getnchannels()==1 and w.getsampwidth()==2
  rate=w.getframerate()
  buf=array('h',w.readframes(w.getnframes()))
  first=next((i for i,x in enumerate(buf) if abs(x)>1),len(buf))/rate
  peak=max(map(abs,buf))/32768
  rms=math.sqrt(sum(x*x for x in buf)/len(buf))/32768
  assert 0<peak<1 and first>.55,(peak,first)
  return f"{len(buf)/rate:.2f} s captured at {rate} Hz. Initial silence {first:.2f} s, peak {20*math.log10(peak):.1f} dBFS, RMS {20*math.log10(rms):.1f} dBFS. No clipped samples."
def audit(name):
 p=base/name
 log=(p/'player.txt').read_text(errors='replace')
 checks=['QA complete','Save error 0','swing0','zipEnd','Mix bus']
 checks+=['Wall sweep x=9.55','crawl','leap'] if name=='range' else ['Window test 1280x720 Windowed','Borderless test','Resolution test 1600x900','Encounter stage=1','Repair stage=2','Restore stage=2','Trial gates=8 completed=True','Charged takeoff height']
 steps=[(key,key in log) for key in checks]
 assert 'Exception:' not in log
 assert all(y for x,y in steps),steps
 with (p/'frames.csv').open() as f: rows=list(csv.DictReader(f))
 assert any(r['hook']=='True' for r in rows)
 assert all(math.isfinite(float(r[c])) for r in rows for c in ('x','y','z','speed'))
 return f"## {name.title()}\n\n{measure(p/'game-mix.wav')}\n\n" + '\n'.join('- '+a for a,b in steps)
report='# Windows run checks\n\nAudio is a mono capture of the first game-listener channel before QA silencing. It excludes the desktop and microphone. Volume figures include silence. Numeric checks cannot establish subjective sound quality. Race gates and mission encounters use scripted positioning.\n\n'+'\n\n'.join(audit(k) for k in ['city','range'])
(base/'Checks.md').write_text(report,encoding='utf8')
print(report)
