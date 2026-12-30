using UnityEngine;

public sealed class MobileInput : MonoBehaviour
{
    [SerializeField] private BallController player;
    [SerializeField] private ThirdPersonCamera playerCamera;
    [SerializeField] private float joystickRadius = 90f;

    private int moveFingerId = -1;
    private int lookFingerId = -1;
    private int jumpFingerId = -1;
    private Vector2 moveOrigin;
    private Vector2 moveValue;
    private Vector2 lastLookPosition;

    private GUIStyle panelStyle;
    private GUIStyle jumpStyle;

    private Rect JumpRect => new Rect(Screen.width - 164f, Screen.height - 142f, 128f, 104f);

    public void Configure(BallController ball, ThirdPersonCamera cameraRig)
    {
        player = ball;
        playerCamera = cameraRig;
    }

    private void Update()
    {
        if (Input.touchCount > 0)
        {
            ReadTouches();
        }
        else
        {
            moveFingerId = -1;
            lookFingerId = -1;
            jumpFingerId = -1;
            ReadKeyboard();
            if (Input.GetMouseButton(1))
                playerCamera?.AddLookInput(new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 18f);
            if (Input.GetKeyDown(KeyCode.Space)) player?.QueueJump();
        }

        player?.SetMoveInput(moveValue);
    }

    public void JumpPressed() => player?.QueueJump();

    private void ReadKeyboard()
    {
        moveValue = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    private void ReadTouches()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 guiPosition = new Vector2(touch.position.x, Screen.height - touch.position.y);

            if (touch.phase == TouchPhase.Began)
            {
                if (JumpRect.Contains(guiPosition) && jumpFingerId == -1)
                {
                    jumpFingerId = touch.fingerId;
                    player?.QueueJump();
                    continue;
                }

                if (touch.position.x < Screen.width * 0.48f && moveFingerId == -1)
                {
                    moveFingerId = touch.fingerId;
                    moveOrigin = touch.position;
                }
                else if (lookFingerId == -1)
                {
                    lookFingerId = touch.fingerId;
                    lastLookPosition = touch.position;
                }
            }

            if (touch.fingerId == jumpFingerId)
            {
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    jumpFingerId = -1;
                continue;
            }

            if (touch.fingerId == moveFingerId)
            {
                Vector2 offset = touch.position - moveOrigin;
                moveValue = Vector2.ClampMagnitude(offset / joystickRadius, 1f);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    moveFingerId = -1;
                    moveValue = Vector2.zero;
                }
            }

            if (touch.fingerId == lookFingerId)
            {
                if (touch.phase == TouchPhase.Moved)
                {
                    playerCamera?.AddLookInput(touch.position - lastLookPosition);
                    lastLookPosition = touch.position;
                }
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    lookFingerId = -1;
            }
        }
    }

    private void OnGUI()
    {
        if (Input.touchSupported == false) return;

        if (panelStyle == null)
        {
            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.alignment = TextAnchor.MiddleCenter;
            panelStyle.fontSize = 22;
            panelStyle.normal.textColor = Color.white;

            jumpStyle = new GUIStyle(GUI.skin.button);
            jumpStyle.alignment = TextAnchor.MiddleCenter;
            jumpStyle.fontSize = 22;
            jumpStyle.fontStyle = FontStyle.Bold;
        }

        Rect stickRect = new Rect(28f, Screen.height - 168f, 136f, 136f);
        GUI.Box(stickRect, "●", panelStyle);
        Vector2 knob = moveValue * 42f;
        Rect knobRect = new Rect(stickRect.center.x - 19f + knob.x,
            stickRect.center.y - 19f - knob.y, 38f, 38f);
        GUI.Box(knobRect, "", GUI.skin.box);

        GUI.Button(JumpRect, "JUMP", jumpStyle);
    }
}
