using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Smooth mobile touch-swipe + mouse-drag first-person camera controller with smooth Object Inspection zoom.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Look Settings")]
        [SerializeField] private Transform playerBody;
        [SerializeField] private float touchSensitivity = 0.22f;
        [SerializeField] private float mouseSensitivity = 0.18f;
        [SerializeField] private float smoothTime = 0.04f;
        [SerializeField] private float minPitch = -72f;
        [SerializeField] private float maxPitch = 78f;

        [Header("Inspect Transition")]
        [SerializeField] private float inspectLerpSpeed = 8f;

        private float targetYaw;
        private float targetPitch;
        private float currentYaw;
        private float currentPitch;
        private float yawVel;
        private float pitchVel;

        private int activeLookTouchId = -1;
        private bool isMouseDragging;
        private bool isInspecting;
        private Vector3 savedLocalPos;
        private Quaternion savedLocalRot;
        private Vector3 inspectWorldPos;
        private Quaternion inspectWorldRot;

        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
        }

        private void Start()
        {
            if (playerBody == null) playerBody = transform.parent;
            targetYaw = currentYaw = playerBody != null ? playerBody.eulerAngles.y : transform.eulerAngles.y;
            float p = transform.localEulerAngles.x;
            if (p > 180f) p -= 360f;
            targetPitch = currentPitch = p;
            savedLocalPos = transform.localPosition;
            savedLocalRot = transform.localRotation;
        }

        public void BindPlayerBody(Transform body)
        {
            playerBody = body;
            if (playerBody != null) targetYaw = currentYaw = playerBody.eulerAngles.y;
        }

        public void EnterInspect(Vector3 targetWorldPosition, Quaternion targetWorldRotation)
        {
            if (!isInspecting)
            {
                savedLocalPos = transform.localPosition;
                savedLocalRot = transform.localRotation;
            }
            inspectWorldPos = targetWorldPosition;
            inspectWorldRot = targetWorldRotation;
            isInspecting = true;
            activeLookTouchId = -1;
            isMouseDragging = false;
        }

        public void ExitInspect()
        {
            isInspecting = false;
        }

        private void LateUpdate()
        {
            if (isInspecting)
            {
                transform.position = Vector3.Lerp(transform.position, inspectWorldPos, 1f - Mathf.Exp(-inspectLerpSpeed * Time.unscaledDeltaTime));
                transform.rotation = Quaternion.Slerp(transform.rotation, inspectWorldRot, 1f - Mathf.Exp(-inspectLerpSpeed * Time.unscaledDeltaTime));
                return;
            }

            // Return smoothly from inspect pose to eye height
            transform.localPosition = Vector3.Lerp(transform.localPosition, savedLocalPos, 1f - Mathf.Exp(-inspectLerpSpeed * Time.deltaTime));

            bool canLook = GameManager.Instance == null || GameManager.Instance.CanCameraLook;
            if (canLook)
            {
                float userSens = SaveManager.Instance != null ? SaveManager.Instance.Data.lookSensitivity : 1f;
                Vector2 delta = ReadLookDelta();
                if (delta.sqrMagnitude > 0.0001f)
                {
                    targetYaw += delta.x * userSens;
                    targetPitch = Mathf.Clamp(targetPitch - delta.y * userSens, minPitch, maxPitch);
                }
            }
            else
            {
                activeLookTouchId = -1;
                isMouseDragging = false;
            }

            currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVel, smoothTime);
            currentPitch = Mathf.SmoothDamp(currentPitch, targetPitch, ref pitchVel, smoothTime);

            if (playerBody != null)
            {
                playerBody.rotation = Quaternion.Euler(0f, currentYaw, 0f);
                transform.localRotation = Quaternion.Euler(currentPitch, 0f, 0f);
            }
            else
            {
                transform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
            }
        }

        private Vector2 ReadLookDelta()
        {
            // 1. Mobile Touch (supports multi-touch while left thumb moves joystick)
            var touches = Touch.activeTouches;
            if (touches.Count > 0)
            {
                for (int i = 0; i < touches.Count; i++)
                {
                    Touch t = touches[i];
                    if (t.phase == TouchPhase.Began && activeLookTouchId == -1)
                    {
                        if (!IsScreenPointOverUI(t.screenPosition))
                        {
                            activeLookTouchId = t.touchId;
                        }
                    }

                    if (t.touchId == activeLookTouchId)
                    {
                        if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                        {
                            activeLookTouchId = -1;
                            return Vector2.zero;
                        }
                        return t.delta * touchSensitivity;
                    }
                }
                return Vector2.zero;
            }

            activeLookTouchId = -1;

            // 2. Editor / Desktop Mouse Drag fallback (left or right mouse button outside UI)
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                bool pressed = mouse.leftButton.isPressed || mouse.rightButton.isPressed;
                bool justPressed = mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame;
                if (justPressed && !IsScreenPointOverUI(mouse.position.ReadValue()))
                {
                    isMouseDragging = true;
                }
                if (!pressed)
                {
                    isMouseDragging = false;
                }
                if (isMouseDragging)
                {
                    return mouse.delta.ReadValue() * mouseSensitivity;
                }
            }

            return Vector2.zero;
        }

        private bool IsScreenPointOverUI(Vector2 screenPos)
        {
            if (EventSystem.current == null) return false;
            PointerEventData ped = new PointerEventData(EventSystem.current) { position = screenPos };
            uiHits.Clear();
            EventSystem.current.RaycastAll(ped, uiHits);
            for (int i = 0; i < uiHits.Count; i++)
            {
                if (uiHits[i].gameObject != null && uiHits[i].gameObject.activeInHierarchy)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
