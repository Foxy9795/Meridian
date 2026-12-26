import csv,math,statistics as st,collections,pathlib
root=pathlib.Path(__file__).resolve().parents[1]/'Evidence'
def rows(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f))
def summary(r):
 t=sorted(float(x['ms']) for x in r)
 return f"{len(r)} | {1000/st.mean(t):.1f} | {1000/st.mean(t[-math.ceil(.01*len(t)):]):.1f} | {st.median(t):.2f} | {t[int(.95*len(t))]:.2f} | {t[int(.99*len(t))]:.2f} | {max(t):.2f} | {sum(v>33.33 for v in t)}"
out=['# Standalone measurements','', 'Windows x64, AMD Ryzen 5 5500U, integrated Radeon 31.0.21925.1001, Unity 6000.6.4f1, built-in forward rendering, DX11, 1280 × 720, hard shadows to 75 m, requested 2× MSAA. Automated player launched uncapped, VSync off. Regular game targets 60 FPS.','',
'The city run uses 640 m road tiles. The lab and journey were captured before road tiling. The logger samples Unity unscaled frame intervals during scripted sequences. FPS is the reciprocal of mean frame time. Low 1% is the reciprocal of the mean of the slowest 1% of frames. Screenshots, logging and other desktop workload can affect results. No GPU timestamp or display-present measurements.','',
'| Run | Frames | FPS | Low 1% | Median ms | p95 ms | p99 ms | Max ms | >33.33 ms |','|---|---:|---:|---:|---:|---:|---:|---:|---:|']
notes=[]
for name in ('range','city','journey'):
 if not (root/name/'frames.csv').exists():continue
 r=rows(root/name/'frames.csv')
 if not r or not r[-1].get('allocatedMB'):continue
 for label,seq in [('all',r)]+[(k,[x for x in r if x['state']==k]) for k in ('glide','swing','wall','zip','idle','climb')]:
  if len(seq)>10:out.append(f'| {name} / {label} | {summary(seq)} |')
 m=rows(root/(name+'-memory.csv'))
 peak=lambda key:max(float(x[key]) for x in m)
 notes.append(f"- {name.capitalize()} reached {peak('workingSetMiB'):.0f} MiB working set and {peak('privateMiB'):.0f} MiB private bytes. {r[-1]['loads']} detail builds, {r[-1]['evictions']} evictions, {max(int(x['pending']) for x in r)} peak requests, {max(int(x['cacheMB']) for x in r)} MiB peak estimated detail geometry.")
 if name=='journey':
  coords=[tuple(float(x[k]) for k in ('x','y','z')) for x in r]
  notes.append(f"- The scripted camera and avatar travelled {sum(math.dist(a,b) for a,b in zip(coords,coords[1:]))/1000:.2f} km in {float(r[-1]['time'])-float(r[0]['time']):.1f} s, crossing {len(set((math.floor(x/128),math.floor(z/128)) for x,y,z in coords))} grid cells. This earlier build predates the later camera, art, audio, collider and mission revisions.")
out+=['']+notes+['','Range is the synthetic 280-building lab. City is Midtown. Both combine ordinary simulation with scripted setup positions, and four 85 m/s streaming passes. Glide rows describe a forced path above the city, bypassing physics. Journey is an independent 90 m/s streaming stress run at 420 m altitude. These paths exercise detail loading, rendering and eviction. They cannot establish foot or tether accessibility, subjective feel, or an absence of visual defects. Process memory sampled every 0.5 seconds includes startup.','', '## Physics trials','',
'The editor experiment uses a PhysX configurable joint, unilateral positional projection and a hybrid analytic arc with force half-steps. Trials cover 50/100/150 Hz physics, simulated 24/60/120 Hz input sampling, 8/32/90 m/s starts, 14/58 m tethers, 22/112 m anchor elevations, two release times, two attachment cycles and wall/no-wall conditions. The custom solvers use a swept plane for this test only. The player uses capsule sweeps. Release delta measures instantaneous velocity edits. Delays are simulated sampling delays.','',
'| Method | Hz | Peak stretch m | Peak gain % | Worst first free arc loss % | Tunnels | Invalid |','|---|---:|---:|---:|---:|---:|---:|']
tests=rows(root/'physics.csv')
for method in ['joint','project','arc']:
 for h in ['50','100','150']:
  a=[x for x in tests if x['method']==method and x['hz']==h]
  mx=lambda k:max(float(x.get(k,0)) for x in a)
  out.append(f"| {method} | {h} | {mx('maxStretch'):.6f} | {mx('peakEnergyGainPct'):.4f} | {mx('firstArcLossPct'):.4f} | {mx('tunnels'):.0f} | {mx('invalid'):.0f} |")
out+=['','The 100 Hz arc controller avoids most projection loss while holding length closely. Player gravity is doubled for quicker descents. Optional assist adds tangential drive, a low-altitude takeoff, slack take-up, near-ground reeling, wall recovery and automatic release when the anchor falls behind. Air control and powered zip are separate mechanics. The arcade assistance changes energy by design.']
(root/'Measurements.md').write_text('\n'.join(out)+'\n',encoding='utf8')
print('\n'.join(out[7:11]))

