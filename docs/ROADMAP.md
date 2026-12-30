# Development roadmap

## Milestone 0 - foundation
- [x] Repository and project structure
- [x] Runtime-generated 200m arena
- [x] Physics ball controller
- [x] Third-person follow camera
- [x] Basic touch and keyboard input
- [ ] Import and play in Unity Editor
- [ ] Verify Android build on a physical device

## Milestone 1 - feel and presentation
- Replace primitive arena materials with a coherent stylized environment.
- Add a proper mobile joystick and camera-look UI.
- Add camera collision smoothing and ball movement feedback.
- Add quality presets (Low / Medium / High).

## Milestone 2 - game loop
- Paintable territory system using chunked mesh/texture data, not one GameObject per square metre.
- Territory ownership, scoring and match timer.
- Boost, shield and bomb pickups.

## Milestone 3 - world scale
- Divide the 200m arena into loadable chunks.
- Add terrain variation, ramps, bridges and landmarks.
- Expand to 400m only after profiling.

## Milestone 4 - opponents and release
- AI ball opponents.
- Android profiling, thermal and battery testing.
- Multiplayer architecture after the offline game loop is fun and stable.
