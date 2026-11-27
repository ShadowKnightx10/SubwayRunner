# Subway Runner (Unity)

A 3-lane endless runner prototype built in **Unity 6 (`6000.6.6f1`)** with procedural track generation, obstacles, coin pickups, score tracking, and keyboard + touch/swipe controls.

![Gameplay Screenshot](Assets/Screenshots/screenshot-20261022-121248.png)

## Features

- **3-Lane Arcade Movement (`PlayerController.cs`)**: Smooth lane switching with dynamic banking tilt, jumping, fast-fall sliding, and gradual forward speed acceleration (`13 m/s` up to `30 m/s`).
- **Dual Input Support**:
  - **Keyboard**: `A` / `D` or `Left` / `Right` to switch lanes, `W` / `Up` / `Space` to jump, `S` / `Down` to slide.
  - **Touch / Mouse Swipe**: Horizontal swipes switch lanes; swipe up jumps; swipe down slides.
- **Procedural Track & Obstacles (`TrackManager.cs`, `Obstacle.cs`)**: Spawns and recycles 36m road segments with tall blocks (lane dodge), low hurdles (jump or dodge), overhead high barriers (slide or dodge), and coin rows/arcs.
- **Collectibles & HUD (`Coin.cs`, `GameManager.cs`, `CameraController.cs`)**: Rotating/bobbing coins (`+50` score each), distance scoring, persistent `PlayerPrefs` high score, camera follow with crash shake, and instant Game Over restart (`Space`, `R`, or tap/click).

## Project Structure

- `Assets/_Project/Scenes/SubwayRunner.unity` — Main playable scene
- `Assets/_Project/Scripts/` — `PlayerController.cs`, `TrackManager.cs`, `GameManager.cs`, `CameraController.cs`, `Coin.cs`, `Obstacle.cs`
- `Assets/_Project/Materials/PlayerMat.mat` — Player material
- `Packages/` & `ProjectSettings/` — Unity `6000.6.6f1` configuration

## Getting Started

1. Open the cloned repository folder in **Unity 6 (`6000.6.6f1`)** via Unity Hub.
2. Open `Assets/_Project/Scenes/SubwayRunner.unity`.
3. Press **Play** in the Editor.
