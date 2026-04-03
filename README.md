# Dues Ex Machina

Starter repository for an iOS game built with **SwiftUI + SpriteKit**.

## Project goal

Build a narrative-driven game where systems gameplay and story progression can evolve independently.

## Current scaffold

This repo includes:

- `project.yml` for [XcodeGen](https://github.com/yonaskolb/XcodeGen)
- `Sources/App` with the app entry point and SwiftUI container view
- `Sources/Game` with a starter `SpriteKit` scene
- `Sources/Shared` with lightweight game state model
- `Tests` with a basic unit test for game state behavior

## Quick start

1. Install XcodeGen (once):
   - `brew install xcodegen`
2. Generate the Xcode project from repo root:
   - `xcodegen generate`
3. Open `DuesExMachina.xcodeproj` in Xcode.
4. Run the `DuesExMachina` scheme on an iOS simulator.

## Suggested next steps

- Replace the placeholder scene label with your first playable interaction.
- Add input handling and camera/level setup in `GameScene`.
- Expand `GameState` into inventory/quest/progression systems.
