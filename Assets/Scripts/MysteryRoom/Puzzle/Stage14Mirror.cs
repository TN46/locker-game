using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage14Mirror : InteractiveObject
    {
        [SerializeField] private Stage14LaserController controller;
        [SerializeField] private int mirrorIndex = 1;
        [SerializeField] private float yawStepDegrees = 45f;
        [SerializeField] private float targetYawDegrees = 0f;

        public int MirrorIndex => mirrorIndex;
        public float TargetYawDegrees => targetYawDegrees;
        public float CurrentYawDegrees => Mathf.Repeat(transform.eulerAngles.y, 360f);

        public override string ActionLabel => $"Rotate Mirror {mirrorIndex} ({Mathf.RoundToInt(CurrentYawDegrees)}°)";

        public void ConfigureMirror(Stage14LaserController ctrl, int index, float startYaw, float goalYaw)
        {
            controller = ctrl; mirrorIndex = index; targetYawDegrees = Mathf.Repeat(goalYaw, 360f);
            objectName = $"Laser Mirror {index}"; canInspect = false; maxInteractDistance = 3.8f;
            SetYaw(startYaw);
        }

        public void SetYaw(float yaw)
        {
            transform.eulerAngles = new Vector3(0f, Mathf.Repeat(yaw, 360f), 0f);
            Physics.SyncTransforms();
            controller?.RecalculateBeam();
        }

        public override void Interact(InteractionManager manager)
        {
            SetYaw(CurrentYawDegrees + yawStepDegrees);
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
            UIManager.Instance?.UpdateInteractionPrompt(this);
        }
    }
}
