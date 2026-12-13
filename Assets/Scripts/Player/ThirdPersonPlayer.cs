using UnityEngine;

namespace Cheprasov.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonPlayer : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float runSpeed = 6.8f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float turnSpeed = 14f;
        [SerializeField] private float joystickRadius = 110f;
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 mobileMove;
        private Vector2 joystickOrigin;
        private int moveFingerId = -1;
        private int runFingerId = -1;
        private bool mobileRun;

        private void Awake() => controller = GetComponent<CharacterController>();

        private void Update()
        {
            ReadTouchControls();
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (input.sqrMagnitude < 0.01f) input = mobileMove;
            input = Vector2.ClampMagnitude(input, 1f);

            Camera cam = Camera.main;
            Vector3 forward = cam ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : Vector3.forward;
            Vector3 right = cam ? Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized : Vector3.right;
            Vector3 move = forward * input.y + right * input.x;

            if (move.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), turnSpeed * Time.deltaTime);

            float speed = (Input.GetKey(KeyCode.LeftShift) || mobileRun) ? runSpeed : walkSpeed;
            controller.Move(move.normalized * speed * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }

        private void ReadTouchControls()
        {
            mobileRun = false;
            bool moveFingerSeen = false;
            bool runFingerSeen = false;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began)
                {
                    if (touch.position.x < Screen.width * 0.48f && moveFingerId == -1)
                    {
                        moveFingerId = touch.fingerId;
                        joystickOrigin = touch.position;
                    }
                    else if (touch.position.x >= Screen.width * 0.48f && runFingerId == -1)
                    {
                        runFingerId = touch.fingerId;
                    }
                }

                if (touch.fingerId == moveFingerId)
                {
                    moveFingerSeen = true;
                    Vector2 delta = touch.position - joystickOrigin;
                    mobileMove = Vector2.ClampMagnitude(delta / joystickRadius, 1f);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        moveFingerId = -1;
                        mobileMove = Vector2.zero;
                    }
                }

                if (touch.fingerId == runFingerId)
                {
                    runFingerSeen = true;
                    mobileRun = true;
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                        runFingerId = -1;
                }
            }

            if (!moveFingerSeen && moveFingerId != -1) { moveFingerId = -1; mobileMove = Vector2.zero; }
            if (!runFingerSeen && runFingerId != -1) runFingerId = -1;
        }

        private void OnGUI()
        {
            if (Application.isMobilePlatform)
            {
                GUI.Box(new Rect(18, Screen.height - 155, 132, 132), "ДВИЖЕНИЕ");
                GUI.Box(new Rect(Screen.width - 154, Screen.height - 105, 136, 82), "УДЕРЖИВАЙ ДЛЯ БЕГА");
            }
        }

        public void SetMobileMove(Vector2 value) => mobileMove = Vector2.ClampMagnitude(value, 1f);
        public void SetMobileRun(bool value) => mobileRun = value;
    }
}
