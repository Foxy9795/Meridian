# Meridian | Manhattan

**Playable Windows development checkpoint.** Kite is an original courier responding to a clinic blackout in Manhattan. Explore freely, interrupt a relay drone, restore a circuit or take a timed route. Full production art, an extended campaign and hyper-realistic rendering remain unfinished.

## Play offline

Start **Build/Meridian.exe** in the workspace, or extract the full Windows ZIP and start **Meridian.exe** inside the Meridian folder. Keep the complete Build folder together. The startup bar runs while the player constructs the geographic shell and solid city. Choose New patrol or press Enter. The game starts near Times Square. Hold the left button with W to build momentum. Release on the upward arc. Look toward a façade and use the right button to close a gap.

The menus are silent. Wind and music start disabled. The Settings menu has master, wind and music sliders. A rising wind bed is available only above 21 m/s. Set Master to zero to silence all game sounds.

| Input | Action |
|---|---|
| WASD, mouse | Move relative to view and look around |
| Shift | Sprint, run up a wall on contact. Use W/S vertically and A/D laterally |
| C on a wall | Crawl, release to detach |
| Space | Jump, jump off wall, redirect a tether or launch during a zip |
| Hold Shift and Space on ground, release Space | Charge takeoff for up to 0.72 s |
| Left mouse held, released | Attach to an actual surface, then coast |
| Right mouse | Powered zip to a visible surface. Press Space near arrival for a stronger launch |
| Left Ctrl, G | Dive or glide while airborne |
| E, Q | Strike near the drone or hold E at the relay. Q rolls and evades a surge |
| T | Start or cancel the eight-gate Broadway trial near Times Square |
| M | World map. Wheel zooms, left drag pans, C centers, right click marks, Delete clears |
| H, N, F3 | Toggle HUD, day/night lighting or diagnostics |
| F5, F9, R | Save, load or return to last ground contact |
| P | Freeze for photo mode. WASD, Q/E move, right drag turns, wheel changes lens, H hides Kite, F12 captures. Esc returns |
| Esc, F11 | Pause or back, toggle borderless/windowed |

Saves and photos live in `%USERPROFILE%\AppData\LocalLow\Dawn Dispatch\Meridian`. Saves are manual. A second save preserves the previous file as a backup. QA uses a separate save name. New patrol resets in-memory mission progress. Saving replaces the current slot.

## Edit and rebuild

Open the Meridian folder in Unity Hub using **Unity 6000.6.4f1** with Windows Standalone support. Open Assets/Manhattan.unity. The scene is a bootstrap. Play mode generates the city from Assets/StreamingAssets. Changes to the scene itself will be overwritten by Forge. Edit the scripts, shader files, FBX source or generation pipeline instead.

From PowerShell in this folder, with the project closed in the editor, run `./forge.ps1` to build Windows x64. The script currently points to the local Unity Hub installation. The builder writes the complete Build directory. Run `./forge.ps1 Trials.Run` separately to regenerate the editor experiments. The machine needs no online services to play.

- Edit Source/Hero/Courier.blend or run Blender 4.5 with `-b -P Source/Hero/build.py` from the project root to regenerate the model and FBX. Regeneration overwrites those two assets.
- [Geographic pipeline](Docs/Geo.md) covers the NYC source files, binary layout and map transform. The bundled runtime data is ready for offline use.
- [Asset manifest](Docs/Assets.md) lists photographic materials. Tools/materials.py fetches absent material sets with Python and requests. Source/score.py rebuilds the original WAV library with NumPy and SciPy.
- Read [movement and camera reference analysis](Docs/Traversal.md), [standalone measurements](Evidence/Measurements.md) and [known limitations](Docs/Checkpoint.md).

## Verify

Run `./test.ps1 range`, `./test.ps1 city`, `./test.ps1 journey` or `./test.ps1 clip` one at a time. These launch visible Windows players for genuine rendering. City changes test window modes temporarily. Only QA runs install the listener capture component which clears the output buffers after recording the game mix. Normal play routes sound to the game audio device. The scripted tests exit automatically. Run `python Tools/report.py` after the results have been written. The movie run renders at fixed simulation time for frame capture and is excluded from frame-rate analysis.

