using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MobileInput : MonoBehaviour
{
    [SerializeField] private BallController player;
    [SerializeField] private ThirdPersonCamera playerCamera;
    [SerializeField] private float joystickRadius = 90f;

    private int moveFingerId = -1;
    private int lookFingerId = -1;
    private Vector2 moveOrigin;
    private Vector2 moveValue;
    private Vector2 lastLookPosition;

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
            if (touch.phase == TouchPhase.Began)
            {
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
}
