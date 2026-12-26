# Development checkpoint · 16 December 2026

## What runs

Meridian is a single-player Windows x64 Unity project. It has a continuous offline Manhattan geographic foundation, an original hero, a short two-stage encounter, recurring repair requests, a time trial and free traversal. The first release goals remain open. The most substantial gaps are character and environment realism, the depth of the city simulation, variety of encounters and long-form content.

## Hardware and rendering

Windows 11 Home, AMD Ryzen 5 5500U, Radeon integrated graphics, driver 31.0.21925.1001, 15.33 GiB visible system RAM, 7,846 MB shared graphics memory, Kingston OM8SBP3512K-AH SSD. About 79 GB free at setup. DirectX 12 and feature level 12_1 are available. The build uses DX11 feature level 11_1 and Unity built-in forward rendering. HDRP would require more transient rendering resources and a shader rewrite. URP offers a separate renderer and additional features. Neither alternative was benchmarked, so the pipeline choice is provisional. The initial working-set goal is 2 GiB. Detailed geometry has a 64 MiB pressure threshold and a 96 MiB eviction threshold. See [measurements](../Evidence/Measurements.md) for actual observed memory.

## Coverage and architecture

- NYC data supplies 45,169 outer rings and 17,580 road polylines. A 59.12 km² borough mesh includes outlying islands. Verified terrestrial or pedestrian-accessible area has not been established. Geographic coverage is much larger than the area tested on foot.
- At startup the player reads the binary, constructs the 128 m cell index and builds inexpensive skyline and collision meshes for the whole dataset. A fixed 100 Hz controller uses capsule sweeps against the persistent geometry. Candidate anchor rays hit actual surfaces. Ground and building masses remain resident. A 1.5 km camera cutoff and atmospheric fade limit visible distance.
- A bounded 7×7 candidate scan uses motion, estimated acceleration, smoothed build latency and pending demand. Recomputing candidates drops stale requests. One higher-detail mesh replaces its predecessor per frame. Hysteresis and cache thresholds trigger eviction. Construction remains on the main thread. Direct operations are timed together. GPU completion, driver allocations, OS memory pressure and shader cost are not separately instrumented.
- Detail is generated from shared materials. This is not a fully asynchronous asset pipeline. Finer props can pop in or clip and some roof elements are cosmetic. No temporal crossfade or citywide interior streaming. Buildings can be mismatched where data has holes, concavities or substituted heights. Landmark crowns are approximate. Streets and terrain are flat. Separate bridge, tunnel and shoreline engineering remains unfinished.

## Player experience and verification limits

The game has real movement, wall contact, a physical cable, arcade assistance, launch, dive, glide and photo controls. The character remains a procedural articulated model. No motion capture, continuous skinned anatomical rig, cinematic dialogue or finished civilian wardrobe. Cars and pedestrians are a local pooled approximation with simple avoidance. They can cross each other or buildings. The mission and trial are small and replayable. No multi-act campaign, deep combat system, detailed interiors, crowds, weather simulation or full progression. No claim of commercial parity or hyper-realism.

The automated runner uses actual standalone rendering and fixed-step movement. Some test cases assign positions, including the eight gate-state checks and placement before combat. Completion of those checks does not measure route difficulty. Tests change display modes through the same Unity APIs used by settings. Mouse clicking through every menu, subjective enjoyment, unrestricted sessions lasting hours and complete island-wide collision coverage remain unverified. The earlier journey uses a forced path and a prior rendering revision. The capture run uses its own simulation clock. Neither is evidence of ordinary swing speed. Profiling and known limits are recorded separately from screenshots.

## Latest Windows run

The final scripted city sequence used a 1280 × 720 window and averaged 52.2 FPS. The slowest 1% averaged 23.7 FPS. Forty-six of 1,872 sampled frames exceeded 33.33 ms. The city shell took 7.84 s to prepare. The preceding version averaged 41.8 FPS with 20.0 FPS lows. Both runs used the same scenario. The change includes both road tiling and a simpler distant glass shader, and background workload was uncontrolled. This is a single comparison, not an isolated GPU benchmark.

The city audio capture begins with 11.44 seconds of silence, including initial loading and menus. Peak level was −27.9 dBFS. No clipped samples were observed. Wind and music were disabled. The visible route clip was recorded before the final road optimization with two scripted starts, one cut and no soundtrack. Full measured tables and source logs are in Evidence.
