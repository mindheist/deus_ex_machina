# Dues Ex Machina

Unity + C# starter repository for a narrative systems game.

## Project goal

Build a narrative-driven game where systemic gameplay and story progression can evolve independently.

## Current scaffold

This repo now includes a Unity project baseline with:

- `Assets/Scripts/Core` for shared state and bootstrapping
- `Assets/Scripts/Gameplay` for moment-to-moment game logic
- `Assets/Scripts/UI` for HUD and title prompt behavior
- `ProjectSettings` and `Packages` configured for a fresh Unity project

Core gameplay prototype in scripts:
- Move player with **WASD** / **Arrow keys**
- Collect resource orbs to advance score
- Complete objective to trigger chapter progression

## Open in Unity

1. Install Unity Hub.
2. Install Unity Editor `6000.0.33f1` (or update `ProjectSettings/ProjectVersion.txt` to your preferred installed version).
3. In Unity Hub, click **Add** and select this repository folder.
4. Open the project.

## Scene setup (first run)

Create a new scene `Assets/Scenes/Main.unity` and wire objects:

1. **GameController** (empty GameObject)
   - Add `GameBootstrap` + `GameController` + `TitlePrompt` scripts.
2. **Player**
   - Add `SpriteRenderer`, `CircleCollider2D`, `Rigidbody2D` (Body Type: Dynamic, Gravity Scale: 0).
   - Add `PlayerController`.
3. **HUD Canvas**
   - Add a Canvas and two TextMeshProUGUI labels (Objective + Score).
   - Add `HUDController` and assign label references.
4. **Resource Orbs**
   - Add several circle/sprite objects with `CircleCollider2D` (Is Trigger: true).
   - Add `ResourceOrb` script on each orb.
5. Assign references in `GameController`:
   - `PlayerController`, `HUDController`, and all `ResourceOrb` instances.

Then press Play.

## Suggested next steps

- Save/load game state to JSON.
- Add chapter data using ScriptableObjects.
- Add dialogue and encounter systems on top of `GameState`.
