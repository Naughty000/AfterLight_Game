
https://github.com/user-attachments/assets/f09a2617-af5f-46aa-9d8c-a1c9dd6a4b6f
# Afterlight

Afterlight is a 2D side-scrolling runner made in Unity. You play a runner carrying energy through the last city before night falls. The game has 5 biomes, 5 levels, a chasing boss at the end and a sunrise ending that finishes the story.

## Demo

Watch demo : Uploading updated_final_game.mp4…


## Play it

Download the Windows build from the [Releases page](https://github.com/Naughty000/AfterLight_Game/releases/tag/v1.0).
Unzip it and run `Afterlight.exe`. You don't need Unity installed.

Windows may warn that the app is unrecognized. Choose **More info**, then **Run anyway**.

## What's in the game

- **Five biomes.** City, Jungle, Desert, Ice and Volcano. Each has its own sky gradient, scenery, ambient particles and obstacle set, plus things that move in the background: cars, swaying vines, tumbleweeds, snow gusts and lava eruptions.
- **Five levels.** Each level has its own goal (distance, energy or survival), gets harder as you go, and unlocks the next one.
- **Level twists.** Ice is slippery, the desert has sandstorms that dim the screen, and the volcano drops rocks after a red warning mark.
- **Missions and outfits.** Seven rotating missions show up in the HUD. You spend the energy you earn on 15 cosmetic items: outfits, hats and trails.
- **A finale.** In Level 5 a giant enemy chases you, and getting caught is an instant game over. If you outrun it, a golden sunrise ends the story.
- **Art made in code.** There are no imported sprites. Biomes, obstacles, UI, the vignette and the glow effects are all generated at runtime, which keeps the project small.
- **Fallback audio.** If you don't import any sound files, `AudioSynth` generates the jump, coin, hit, power-up, slide and win sounds itself.

## Controls

| Action | Key |
|---|---|
| Jump | Space / W / Up arrow |
| Slide | S / Down arrow |
| Move | A / D / Left and Right arrows |
| Pause | Esc / P |
| Start the last level | Enter |
| Touch | Right half of the screen jumps, left half slides |

## Run it from source

1. Install Unity 6, or a recent LTS version, through Unity Hub.
2. Open this project folder in Unity.
3. Press Play in any scene.

You don't need to set up a scene. `Bootstrap.cs` builds the whole world when the game starts.

## Project structure

```
Assets/
├── Scripts/            Gameplay and UI code
└── Resources/
    ├── Biomes/         BiomeDefinition ScriptableObjects (5)
    ├── Levels/         LevelDefinition ScriptableObjects (5)
    ├── Obstacles/      ObstacleData assets (5)
    ├── PowerUps/       PowerUpData assets (3)
    └── Sounds/         Sound effects (jump, coin, hit, powerup, slide, win)
        └── Music/      Optional music loop for each biome
Packages/               Unity package manifest
```

## How it's built

Nothing is placed in the scene by hand. `Bootstrap.cs` runs through `[RuntimeInitializeOnLoadMethod]` and creates everything at startup. The code uses these patterns:

- **Singleton:** `GameManager`, `ScoreManager`, `DifficultyManager`, `PowerUpController`, `SpawnFactory`, `BiomeManager`, `LevelManager`, `Missions`, `Outfits` and `AudioManager`.
- **Observer:** `GameEvents` is a static event bus (RunStarted, EnergyCollected, LifeLost, NearMiss, MissionCompleted, RunWon, RunEnded and others), so systems react to each other without direct references.
- **Inheritance and polymorphism:** an abstract `Obstacle` class with five subclasses: `JumpOverObstacle`, `SlideUnderObstacle`, `DodgeAroundObstacle`, `FlyingEnemyObstacle` and `FallingHazardObstacle`.
- **Interface:** `PlayerHealth` implements `IHittable`.
- **Factory:** `SpawnFactory` builds obstacles, energy groups and power-ups from `ObstacleData` and `PowerUpData` assets.
- **ScriptableObject data:** `BiomeDefinition`, `LevelDefinition`, `ObstacleData` and `PowerUpData`.
- **Events and coroutines:** the countdown, the pace director, the sunrise ending and the chase logic.
- **PlayerPrefs and JSON:** best scores, the energy bank, mission and outfit state, the daily challenge and run stats are all saved.

## Save data

Progress is stored in `PlayerPrefs` under keys such as:

- `Afterlight.BestDistance_Easy`, `_Medium`, `_Hard` and `_Daily`
- `Afterlight.TotalEnergy` for the energy bank
- `Afterlight.RunStats`, which holds JSON
- `Mission_*`, `Outfit_*`, `Hat_*` and `Trail_*`
- `StoryComplete`, set once Level 5 is beaten

To reset your progress, use **Edit > Clear All PlayerPrefs** in the Unity Editor.

## Adding your own audio

Put these files in `Assets/Resources/Sounds/` to replace the generated tones:

- `jump`, `slide`, `coin`, `hit`, `powerup` and `win`
- For music, put `city`, `jungle`, `desert`, `ice` and `volcano` in `Assets/Resources/Sounds/Music/`

Without them the game still works. It uses the `AudioSynth` tones and has no music.

## License

We made this for the CSE-427 / EC-334 Game Design and Development course. You're welcome to reuse the code for personal or educational projects.

## Credits

- **Engine:** Unity 2D (URP) and C#
- **Design and code:** Arooj Abbas and Areej Fatima
- **Course:** EC-334 / CSE-427 Game Design and Development
