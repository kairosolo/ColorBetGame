# ColorBetGame

A Unity color-wheel betting game with IMGUI controls, animated wheel visuals, and optional Groq-powered NPC commentary.

## Features

- Pick a color and bet on a 3-slot color wheel spin
- Payouts: 1 match = 2x, 2 matches = 5x, 3 matches = 15x
- Save/load progress locally
- NPC chat panel with AI commentary on each spin (Groq API key optional)

## Requirements

- Unity 6 (6000.x)
- Universal Render Pipeline (2D)

## Getting Started

1. Open the project in Unity Hub.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press Play.

## NPC Chat Setup

To enable live AI commentary, add your Groq API key on the `NpcChat` component in the scene.

## Project Structure

- `Assets/Scripts/ColorBetGame.cs` — game logic and bet UI
- `Assets/Scripts/ColorBetVisuals.cs` — wheel and scene visuals
- `Assets/Scripts/NpcChat.cs` — NPC chat and Groq integration
- `Assets/Scripts/PlayerSaveSystem.cs` — local save data
