using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage25CloneMirror : InteractiveObject
    {
        [SerializeField] private Stage25MirrorCloneController controller;
        [SerializeField] private int mirrorIndex;
        [SerializeField] private bool isDecoy;
        [SerializeField] private int targetAngle = 90;
        [SerializeField] private int currentAngle = 0;
        [SerializeField] private TextMeshPro reflectionText;
        [SerializeField] private string alignedDigit = "6";
        [SerializeField] private string unalignedText = "?";

        public int MirrorIndex => mirrorIndex;
        public bool IsDecoy => isDecoy;
        public int CurrentAngle => currentAngle;
        public int TargetAngle => targetAngle;
        public bool IsAligned => isDecoy || (currentAngle % 360 == targetAngle % 360);
        public override string ActionLabel => $"Rotate Mirror #{mirrorIndex + 1} ({currentAngle}°)";

        public void ConfigureMirror(Stage25MirrorCloneController ctrl, int idx, bool decoy, int tgtAngle, string digit, TextMeshPro txt, int startAngle = 0)
        {
            controller = ctrl;
            mirrorIndex = idx;
            isDecoy = decoy;
            targetAngle = tgtAngle;
            alignedDigit = digit;
            reflectionText = txt;
            currentAngle = startAngle;
            objectName = decoy ? $"Ornate Mirror #{idx + 1}" : $"Clone Mirror #{idx + 1}";
            canInspect = false;
            maxInteractDistance = 3.5f;
            RefreshVisual();
        }

        public void RotateStep()
        {
            currentAngle = (currentAngle + 90) % 360;
            transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
            RefreshVisual();
            controller?.OnMirrorRotated(this);
        }

        public void SetAngleDirect(int angle)
        {
            currentAngle = ((angle % 360) + 360) % 360;
            transform.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            if (reflectionText == null) return;
            if (isDecoy)
            {
                reflectionText.text = currentAngle == 180 ? "DECOY: 9999" : $"REFLECT {currentAngle}°";
                reflectionText.color = Palette.MutedSlate;
            }
            else if (IsAligned)
            {
                reflectionText.text = alignedDigit;
                reflectionText.color = Palette.EmeraldSuccess;
            }
            else
            {
                reflectionText.text = unalignedText;
                reflectionText.color = Palette.BrassAccent;
            }
        }

        public override void Interact(InteractionManager manager)
        {
            RotateStep();
        }
    }
}
