# Standalone measurements

Windows x64, AMD Ryzen 5 5500U, integrated Radeon 31.0.21925.1001, Unity 6000.6.4f1, built-in forward rendering, DX11, 1280 × 720, hard shadows to 75 m, requested 2× MSAA. Automated player launched uncapped, VSync off. Regular game targets 60 FPS.

The city run uses 640 m road tiles. The lab and journey were captured before road tiling. The logger samples Unity unscaled frame intervals during scripted sequences. FPS is the reciprocal of mean frame time. Low 1% is the reciprocal of the mean of the slowest 1% of frames. Screenshots, logging and other desktop workload can affect results. No GPU timestamp or display-present measurements.

| Run | Frames | FPS | Low 1% | Median ms | p95 ms | p99 ms | Max ms | >33.33 ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| range / all | 3368 | 90.3 | 31.7 | 7.99 | 22.39 | 25.68 | 78.10 | 7 |
| range / glide | 2033 | 88.2 | 32.3 | 8.84 | 22.47 | 25.68 | 42.53 | 5 |
| range / swing | 649 | 92.7 | 34.1 | 7.59 | 22.56 | 26.59 | 35.21 | 1 |
| range / wall | 116 | 98.8 | 42.2 | 6.20 | 22.79 | 23.17 | 24.19 | 0 |
| range / zip | 94 | 94.5 | 41.3 | 7.37 | 22.92 | 24.24 | 24.24 | 0 |
| range / idle | 90 | 89.2 | 12.8 | 7.36 | 18.05 | 78.10 | 78.10 | 1 |
| range / climb | 70 | 100.1 | 43.8 | 5.95 | 22.37 | 22.84 | 22.84 | 0 |
| city / all | 1872 | 52.2 | 23.7 | 19.13 | 29.83 | 36.32 | 57.11 | 46 |
| city / glide | 1262 | 54.7 | 27.4 | 17.92 | 28.38 | 34.21 | 40.67 | 19 |
| city / swing | 336 | 47.8 | 23.4 | 21.18 | 30.94 | 37.72 | 49.56 | 12 |
| city / wall | 47 | 47.6 | 24.8 | 21.19 | 33.79 | 40.30 | 40.30 | 3 |
| city / zip | 19 | 40.5 | 17.5 | 23.82 | 57.11 | 57.11 | 57.11 | 3 |
| city / idle | 51 | 50.1 | 34.2 | 21.05 | 26.46 | 29.20 | 29.20 | 0 |
| journey / all | 28062 | 120.6 | 44.2 | 8.12 | 10.07 | 15.79 | 94.51 | 28 |
| journey / glide | 28062 | 120.6 | 44.2 | 8.12 | 10.07 | 15.79 | 94.51 | 28 |

- Range reached 311 MiB working set and 404 MiB private bytes. 95 detail builds, 56 evictions, 12 peak requests, 0 MiB peak estimated detail geometry.
- City reached 1180 MiB working set and 1389 MiB private bytes. 146 detail builds, 99 evictions, 10 peak requests, 2 MiB peak estimated detail geometry.
- Journey reached 1257 MiB working set and 1620 MiB private bytes. 719 detail builds, 483 evictions, 12 peak requests, 5 MiB peak estimated detail geometry.
- The scripted camera and avatar travelled 20.94 km in 232.7 s, crossing 179 grid cells. This earlier build predates the later camera, art, audio, collider and mission revisions.

Range is the synthetic 280-building lab. City is Midtown. Both combine ordinary simulation with scripted setup positions, and four 85 m/s streaming passes. Glide rows describe a forced path above the city, bypassing physics. Journey is an independent 90 m/s streaming stress run at 420 m altitude. These paths exercise detail loading, rendering and eviction. They cannot establish foot or tether accessibility, subjective feel, or an absence of visual defects. Process memory sampled every 0.5 seconds includes startup.

## Physics trials

The editor experiment uses a PhysX configurable joint, unilateral positional projection and a hybrid analytic arc with force half-steps. Trials cover 50/100/150 Hz physics, simulated 24/60/120 Hz input sampling, 8/32/90 m/s starts, 14/58 m tethers, 22/112 m anchor elevations, two release times, two attachment cycles and wall/no-wall conditions. The custom solvers use a swept plane for this test only. The player uses capsule sweeps. Release delta measures instantaneous velocity edits. Delays are simulated sampling delays.

| Method | Hz | Peak stretch m | Peak gain % | Worst first free arc loss % | Tunnels | Invalid |
|---|---:|---:|---:|---:|---:|---:|
| joint | 50 | 0.124897 | 0.3910 | 48.2016 | 0 | 0 |
| joint | 100 | 0.293482 | 0.1972 | 32.1750 | 0 | 0 |
| joint | 150 | 0.350639 | 0.1321 | 24.2266 | 0 | 0 |
| project | 50 | 0.000008 | 0.0075 | 48.7904 | 0 | 0 |
| project | 100 | 0.000009 | 0.0021 | 32.5585 | 0 | 0 |
| project | 150 | 0.000009 | 0.0031 | 24.4951 | 0 | 0 |
| arc | 50 | 0.000009 | 0.0158 | 27.4539 | 0 | 0 |
| arc | 100 | 0.000008 | 0.0039 | 15.8618 | 0 | 0 |
| arc | 150 | 0.000009 | 0.0028 | 11.0177 | 0 | 0 |

The 100 Hz arc controller avoids most projection loss while holding length closely. Player gravity is doubled for quicker descents. Optional assist adds tangential drive, a low-altitude takeoff, slack take-up, near-ground reeling, wall recovery and automatic release when the anchor falls behind. Air control and powered zip are separate mechanics. The arcade assistance changes energy by design.
