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
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 mobileMove;
        private bool mobileRun;

        private void Awake() => controller = GetComponent<CharacterController>();

        private void Update()
        {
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

        public void SetMobileMove(Vector2 value) => mobileMove = Vector2.ClampMagnitude(value, 1f);
        public void SetMobileRun(bool value) => mobileRun = value;
    }
}
