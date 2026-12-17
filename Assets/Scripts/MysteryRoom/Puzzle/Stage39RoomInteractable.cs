using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage39RoomInteractable : InteractiveObject
    {
        [SerializeField] private Stage39MultiRoomController controller;
        [SerializeField] private bool isLaserMirror;
        [SerializeField] private int itemIndex; // symbol 0..3 or mirror 0..1
        [SerializeField] private string symbolName = "Star";
        [SerializeField] private int targetAngle = 90;
        [SerializeField] private int currentAngle = 0;

        public bool IsLaserMirror => isLaserMirror;
        public int ItemIndex => itemIndex;
        public string SymbolName => symbolName;
        public int CurrentAngle => currentAngle;
        public bool IsMirrorAligned => currentAngle % 360 == targetAngle % 360;
        public override string ActionLabel => isLaserMirror
            ? $"Rotate Relay Mirror #{itemIndex + 1} ({currentAngle}°)"
            : $"Press Symbol Stone: {symbolName}";

        public void ConfigureMultiRoomItem(Stage39MultiRoomController ctrl, bool mirror, int idx, string symName, int tgtAng = 90)
        {
            controller = ctrl;
            isLaserMirror = mirror;
            itemIndex = idx;
            symbolName = symName;
            targetAngle = tgtAng;
            objectName = mirror ? $"Laser Mirror #{idx + 1}" : $"Symbol Stone ({symName})";
            canInspect = false;
            maxInteractDistance = 3.6f;
        }

        public void RotateMirrorStep()
        {
            currentAngle = (currentAngle + 90) % 360;
            transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
        }

        public void SetMirrorDirect(int angle)
        {
            currentAngle = ((angle % 360) + 360) % 360;
            transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (isLaserMirror) controller.OnMirrorInteracted(this);
            else controller.OnSymbolPressed(this);
        }
    }
}
