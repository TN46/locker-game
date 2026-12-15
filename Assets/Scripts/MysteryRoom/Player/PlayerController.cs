using UnityEngine;
using UnityEngine.InputSystem;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Smooth first-person movement controller driven by MobileJoystick + Keyboard fallback.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private float acceleration = 12f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private MobileJoystick joystick;

        private CharacterController controller;
        private Vector3 currentHorizontalVelocity;
        private float verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public void BindJoystick(MobileJoystick joy)
        {
            joystick = joy;
        }

        private void Update()
        {
            if (controller == null || !controller.enabled) return;

            bool canMove = GameManager.Instance == null || GameManager.Instance.CanPlayerMove;
            Vector2 moveInput = canMove ? ReadMovementInput() : Vector2.zero;

            Vector3 desiredDir = transform.right * moveInput.x + transform.forward * moveInput.y;
            if (desiredDir.sqrMagnitude > 1f) desiredDir.Normalize();

            Vector3 targetHoriz = desiredDir * moveSpeed;
            currentHorizontalVelocity = Vector3.Lerp(currentHorizontalVelocity, targetHoriz, 1f - Mathf.Exp(-acceleration * Time.deltaTime));

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 motion = currentHorizontalVelocity;
            motion.y = verticalVelocity;
            controller.Move(motion * Time.deltaTime);
        }

        private Vector2 ReadMovementInput()
        {
            Vector2 input = joystick != null ? joystick.InputVector : Vector2.zero;

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                float kx = 0f;
                float ky = 0f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) kx -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) kx += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) ky -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) ky += 1f;
                if (Mathf.Abs(kx) > 0.01f || Mathf.Abs(ky) > 0.01f)
                {
                    input += new Vector2(kx, ky);
                }
            }

            if (input.sqrMagnitude > 1f) input.Normalize();
            return input;
        }
    }
}
