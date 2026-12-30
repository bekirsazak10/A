# ColorArena3D

A mobile-first Unity 3D rolling-ball arena prototype.

## Prototype goals
- Third-person follow camera with touch-look support.
- Physics-driven rolling ball.
- Runtime-generated 200 x 200 metre test arena.
- Mobile-friendly on-screen movement and jump controls.
- Basic territory painting: the ball claims each 2 x 2 metre grid cell it rolls over.
- Foundation for AI opponents and streamed world chunks.

## Unity
- Target editor: Unity 6 LTS (6000.0.x)
- Render pipeline: Built-in for the first prototype to keep setup simple.
- Platform target: Android.

## Open the project
1. Install Unity Hub and a Unity 6 LTS editor with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Clone this repository.
3. In Unity Hub, choose **Add project from disk** and select the repository folder.
4. Open the project and let Unity import assets.
5. Open `Assets/Scenes/Main.unity` and press Play.

The first prototype creates its arena and player at runtime. It includes a visible mobile joystick and jump control. It is a foundation, not a finished game. Android builds and device performance still need testing on a real device.

## Input setup
- The current controls use Unity's legacy `Input` API (`Input.GetAxis` and `Input.touchCount`). In **Edit > Project Settings > Player > Other Settings**, set **Active Input Handling** to **Input Manager (Old)** or **Both**. Restart the Editor if Unity asks.

## Controls
- Desktop: WASD / arrow keys to move, Space to jump, mouse to look.
- Touch: visible joystick at bottom-left to move, drag the right side to look, and the JUMP button at bottom-right.

## Project structure
- `Assets/Scripts/Core`: bootstrap and runtime setup.
- `Assets/Scripts/Player`: ball physics and input.
- `Assets/Scripts/Camera`: third-person camera.
- `Assets/Scripts/World`: arena generation.

## Roadmap
1. Playable movement + camera prototype.
2. Arena art pass and environment props.
3. Expand territory painting with teams, contested cells and scoring.
4. AI opponents and power-ups.
5. Chunk streaming for larger maps.
6. Android profiling and optimization.
7. Multiplayer only after the single-player loop is stable.
