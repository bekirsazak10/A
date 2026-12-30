# Prototype test checklist

Run these checks in the Unity Editor before calling the prototype playable.

## Editor setup
- Open with Unity 6 LTS.
- Set Active Input Handling to Input Manager (Old) or Both.
- Open Assets/Scenes/Main.unity and press Play.
- Check the Console for compile errors and missing-script warnings.

## Movement and camera
- WASD and arrow keys move the ball relative to the camera.
- Space makes the ball jump while grounded.
- Hold the right mouse button and move the mouse to rotate the camera.
- Camera follows smoothly and does not pass through arena props.

## Android touch
- Build and install on a physical Android device.
- Bottom-left joystick moves the ball and returns to neutral after release.
- Dragging on the right side rotates the camera.
- JUMP button triggers one jump per press.
- Test multiple fingers at the same time.

## Known limitations
- Arena props are temporary primitive shapes.
- No territory painting, AI opponents, power-ups, world streaming or multiplayer yet.
- On-screen controls and physics have not yet been validated in Unity Editor or on a device.
