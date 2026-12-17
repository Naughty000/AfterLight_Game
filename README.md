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
