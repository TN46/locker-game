using UnityEngine;
using UnityEngine.InputSystem;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Performs center-screen raycasting from the player camera, highlights targeted InteractiveObjects,
    /// manages Inspection mode, and exposes TriggerCurrentInteraction() for mobile & keyboard input.
    /// </summary>
    public class InteractionManager : MonoBehaviour
    {
        public static InteractionManager Instance { get; private set; }

        [Header("Raycast Settings")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private float raycastRange = 4.5f;
        [SerializeField] private LayerMask interactLayerMask = ~0;

        private InteractiveObject currentTarget;
        private InteractiveObject inspectedObject;

        public InteractiveObject CurrentTarget => currentTarget;
        public InteractiveObject InspectedObject => inspectedObject;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            if (playerCamera == null) playerCamera = Camera.main;
            if (cameraController == null && playerCamera != null)
            {
                cameraController = playerCamera.GetComponent<CameraController>();
            }
        }

        public void BindCamera(Camera cam, CameraController camCtrl)
        {
            playerCamera = cam;
            cameraController = camCtrl;
        }

        private void Update()
        {
            if (playerCamera == null) return;

            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                ClearCurrentTarget();
                return;
            }

            UpdateTargetRaycast();

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.eKey.wasPressedThisFrame && currentTarget != null)
            {
                TriggerCurrentInteraction();
            }
        }

        private void UpdateTargetRaycast()
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            InteractiveObject hitObj = null;

            if (Physics.Raycast(ray, out RaycastHit hit, raycastRange, interactLayerMask, QueryTriggerInteraction.Collide))
            {
                hitObj = hit.collider.GetComponentInParent<InteractiveObject>();
                if (hitObj != null && hit.distance > hitObj.MaxInteractDistance)
                {
                    hitObj = null;
                }
            }

            if (hitObj != currentTarget)
            {
                if (currentTarget != null) currentTarget.SetHighlighted(false);
                currentTarget = hitObj;
                if (currentTarget != null) currentTarget.SetHighlighted(true);

                if (UIManager.Instance != null)
                {
                    UIManager.Instance.UpdateInteractionPrompt(currentTarget);
                }
            }
        }

        private void ClearCurrentTarget()
        {
            if (currentTarget != null)
            {
                currentTarget.SetHighlighted(false);
                currentTarget = null;
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.UpdateInteractionPrompt(null);
                }
            }
        }

        public void TriggerCurrentInteraction()
        {
            if (currentTarget == null) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            currentTarget.Interact(this);
        }

        public void BeginInspect(InteractiveObject target)
        {
            if (target == null || cameraController == null || playerCamera == null) return;

            inspectedObject = target;
            target.GetInspectPose(playerCamera.transform, out Vector3 worldPos, out Quaternion worldRot);
            cameraController.EnterInspect(worldPos, worldRot);

            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxType.Inspect);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.Inspecting);
            if (UIManager.Instance != null) UIManager.Instance.ShowInspectPanel(target.ObjectName, target.InspectDescription);
        }

        public void EndInspect()
        {
            inspectedObject = null;
            if (cameraController != null) cameraController.ExitInspect();
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Inspecting)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
            if (UIManager.Instance != null) UIManager.Instance.HideInspectPanel();
        }
    }
}
