# Asset and data manifest

| Source | Use | Terms |
|---|---|---|
| [NYC Open Data](https://cityofnewyork.github.io/opendatatsm/publicpolicies.html) | Offline building rings, road lines, land, park polygons and derived map | See [geographic record](Geo.md) for agency attribution, dataset URLs, transforms, substitutions and limits. |
| [Poly Haven](https://polyhaven.com/license) | PBR surface maps and panorama | CC0. Assets downloaded from Poly Haven for offline redistribution with this project. |
| Unity Technologies | Unity engine, built-in rendering, editor-generated runtime dependencies | Unity terms apply to editor and redistributable player components. No editor binary included. |
| Original project assets | Kite model, costume, materials, procedural animation, drone, vehicles, signs, vegetation, sounds, score and story | Created for Meridian. No Marvel character or game assets included. |

## Poly Haven inventory

The material downloader in `Tools/materials.py` uses file records and MD5 checks when available. Texture maps are shared between all instances. The tone-mapped panorama is used for the sky and an approximation of sky glare on glazing.

| Asset page | Resources file |
|---|---|
| [Brick Wall 003](https://polyhaven.com/a/brick_wall_003) | Brick.jpg |
| [Brushed Concrete 03](https://polyhaven.com/a/brushed_concrete_03) | Stone.jpg |
| [Asphalt 02](https://polyhaven.com/a/asphalt_02) | Road.jpg and RoadNormal.jpg |
| [Concrete Pavement](https://polyhaven.com/a/concrete_pavement) | Pavement.jpg and PavementNormal.jpg |
| [Grass Path 2](https://polyhaven.com/a/grass_path_2) | Park.jpg and ParkNormal.jpg |
| [Kloofendal 38d Partly Cloudy Pure Sky](https://polyhaven.com/a/kloofendal_38d_partly_cloudy_puresky) | Sky.jpg |

The game's world and public datasets have no official connection to the commercial games used for design research. See [design comparison](Traversal.md).

## Sound

The initial continuous synthesized drone and pitched traversal chirps were replaced. Source/score.py generates the current transient sound library, high-speed air layer and optional underscore offline. No microphones, commercial samples or third-party music were used. The automated player attaches a listener filter that copies only the game mix before clearing the output. The exported audit WAVs contain no desktop audio.
