# AFTERLIGHT — a neon survival run

A 2D side-scrolling runner built in Unity, where you carry energy through the last city before night falls. **5 biomes**, **5 levels**, **chasing finale** and a **Sunrise ending**.

## Highlights

- 🏙️ **5 distinct biomes** — City, Jungle, Desert, Ice, Volcano — each with its own sky gradient, scenery, ambient particles, obstacle set and living elements (cars, swaying vines, tumbleweeds, snow gusts, lava eruptions).
- ⚡ **Level progression** — 5 levels with unique goals (Distance / Energy / Survival), progressive difficulty and unlock chain.
- 🧊 **Level twists** — ice is slippery, desert has sandstorms that dim the world, volcano has falling rocks with red warning marks.
- 🎯 **Missions & outfits** — 7 rotating missions tracked in the HUD, 15 cosmetic items (outfits / hats / trails) purchasable in the shop with earned energy.
- 👁️ **Finale** — a giant chasing enemy in Level 5 with an instant game over if caught, leading to a golden **SUNRISE** ending that completes the story.
- 🎨 **Procedural art** — no imported sprite assets; everything (biomes, obstacles, UI, vignette, glow) is generated in code for a compact, self-contained project.
- 🎵 **Procedural audio fallback** — `AudioSynth` generates jump / coin / hit / powerup / slide / win tones if no audio clips are imported.

## Controls

| Action | Key |
|---|---|
| Jump | Space / W / ↑ |
| Slide | S / ↓ |
| Move | A / D / ← → |
| Pause | Esc / P |
| Start last level | Enter |
| Touch | Right half = Jump, Left half = Slide |

## How to run

1. Install **Unity 6 (or your LTS version)** via Unity Hub
2. Open this project folder in Unity
3. Press **Play** in any scene — the entire world is built at runtime by `Bootstrap.cs` (no scene setup needed)

## Project structure
Assets/
├── Scripts/ # All gameplay & UI code
└── Resources/
├── Biomes/ # BiomeDefinition ScriptableObjects (5)
├── Levels/ # LevelDefinition ScriptableObjects (5)
├── Obstacles/ # ObstacleData assets (5)
├── PowerUps/ # PowerUpData assets (3)
├── Sounds/ # SFX clips (jump, coin, hit, powerup, slide, win)
└── Sounds/Music/ # Optional music loops per biome
Packages/ # Unity package manifest



## Architecture

The game builds itself at startup through `Bootstrap.cs` (`[RuntimeInitializeOnLoadMethod]`) — no scene objects are placed by hand. Key patterns:

- **Singleton** — `GameManager`, `ScoreManager`, `DifficultyManager`, `PowerUpController`, `SpawnFactory`, `BiomeManager`, `LevelManager`, `Missions`, `Outfits`, `AudioManager`
- **Observer** — `GameEvents` static event bus (RunStarted, EnergyCollected, LifeLost, NearMiss, MissionCompleted, RunWon, RunEnded, …)
- **Inheritance + polymorphism** — abstract `Obstacle` with 5 concrete subclasses (`JumpOverObstacle`, `SlideUnderObstacle`, `DodgeAroundObstacle`, `FlyingEnemyObstacle`, `FallingHazardObstacle`)
- **Interface** — `IHittable` implemented by `PlayerHealth`
- **Factory** — `SpawnFactory` builds obstacles, energy groups and power-ups from `ObstacleData` / `PowerUpData` assets
- **ScriptableObject data** — `BiomeDefinition`, `LevelDefinition`, `ObstacleData`, `PowerUpData`
- **Events + coroutines** — countdown, pace director, sunrise ending, chase logic
- **PlayerPrefs + JSON** — saves best scores, energy bank, mission/outfit state, daily challenge, run stats

## Save data

All persistence uses `PlayerPrefs` under keys like:
- `Afterlight.BestDistance_Easy` / `_Medium` / `_Hard` / `_Daily`
- `Afterlight.TotalEnergy` (energy bank)
- `Afterlight.RunStats` (JSON)
- `Mission_*`, `Outfit_*`, `Hat_*`, `Trail_*`
- `StoryComplete` (flag once Level 5 is beaten)

To reset progress: **Edit → Clear All PlayerPrefs** in the Unity Editor.

## Optional — audio files

Drop the following files into `Assets/Resources/Sounds/` to override the synthesized fallback tones:

- `jump`, `slide`, `coin`, `hit`, `powerup`, `win`
- Music per biome in `Assets/Resources/Sounds/Music/`: `city`, `jungle`, `desert`, `ice`, `volcano`

If you skip this, the game still plays using `AudioSynth` procedural tones (no music).

## License

This project was created as coursework for **CSE-427 / EC-334 Game Design and Development**. You may reuse the code for personal / educational purposes.

## Credits

- **Engine**: Unity 2D (URP), C#
- **Design & code**: Arooj Abbas & Areej Fatima
- **Course**: EC-334 / CSE-427 Game Design & Development
