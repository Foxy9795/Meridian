"""Offline original Foley and underscore. No external samples."""
from pathlib import Path
import numpy as np
from scipy import signal
from scipy.io import wavfile
rng=np.random.default_rng(104)
rate=44100
dest=Path(__file__).resolve().parents[1]/'Assets'/'Resources'/'Audio'
dest.mkdir(exist_ok=True)
def timeline(duration):return np.arange(round(duration*rate))/rate
def band(t,lo,hi):
 y=signal.sosfilt(signal.butter(3,(lo,hi),fs=rate,btype='bandpass',output='sos'),rng.normal(size=t.size))
 return y/np.std(y)
def envelope(t,start,attack,decay):
 u=np.maximum(0,t-start)
 return (1-np.exp(-u/attack))*np.exp(-u/decay)
def save(name,y,peak):
 y=y/np.max(np.abs(y))*peak
 y[:120]*=np.linspace(0,1,120);y[-500:]*=np.linspace(1,0,500)
 wavfile.write(dest/(name+'.wav'),rate,(y*32766).astype(np.int16))
for name in ['attach','release','zip','land','jump','hit','alert','clear']:
 t=timeline(1.3)
 def e(a,b,c):return envelope(t,a,b,c)
 def n(a,b):return band(t,a,b)
 if name=='attach':
  y=n(200,1650)*e(.002,.004,.024)+.34*n(540,4500)*e(.03,.002,.032)+.6*n(170,395)*e(.021,.008,.078)
 elif name=='zip':
  y=n(100,410)*e(0,.055,.14)+.48*n(520,1600)*e(.034,.035,.093)+.18*n(1600,4700)*e(.1,.04,.055)
 elif name in ('jump','release'):
  y=n(130,410)*e(0,.025,.08)+n(640,2500)*e(.022,.003,.05)*.39
  if name=='jump':y+=n(70,180)*e(.002,.007,.04)
 elif name in ('land','hit'):
  y=n(55,135)*e(.002,.004,.082)+.48*n(170,370)*e(.01,.008,.064)+.29*n(700,3000)*e(.011,.005,.053)
  y+=n(90,215)*e(.087,.004,.058)*.6
  if name=='hit':y+=.52*n(380,1500)*e(0,.002,.025)
 elif name=='alert':
  y=n(80,215)*(e(0,.015,.08)+.72*e(.22,.012,.09))
 else:
  y=sum(np.sin(2*np.pi*freq*t)*e(start,.038,.22) for freq,start in [(293.66,0),(440,.09),(554.37,.19)])*.45
 save(name,y,.18 if name in ('hit','land') else .105)
t=timeline(10)
save('air',(band(t,58,250)+.2*band(t,300,850))*(.77+.11*np.cos(t*np.pi)+.12*np.sin(t*np.pi*.6))*np.minimum(1,np.minimum(t,10-t)*3),.14)
# Optional slow, overlapping, felt-key arpeggios. No waveform resets at chord boundaries.
t=timeline(32);y=np.zeros_like(t)
for i,chord in enumerate([[45,52,60,64,71],[41,48,57,60,67],[48,55,59,64,67],[43,50,57,62,69],[45,52,59,64,72],[41,48,55,60,69],[38,45,53,60,64],[43,50,57,59,62]]):
 for j,midi in enumerate(chord):
  freq=440*2**((midi-69)/12)
  phase=2*np.pi*freq*((t-i*4-[0,.39,1.5,2.05,2.95][j])%32)
  env=envelope(phase/(2*np.pi*freq),0,.031+j*.011,1.17+j*.12)
  y+=env*(np.sin(phase)+.20*np.sin(2.002*phase)+.07*np.sin(3.007*phase))*(.9-j*.095)
save('score',y,.16)
