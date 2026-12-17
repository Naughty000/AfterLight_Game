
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
