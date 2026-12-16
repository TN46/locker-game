using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Wall-mounted switch that turns ON Stage 6's ceiling fan and triggers the hidden key drop after a brief delay.
    /// </summary>
    public class FanSwitchController : InteractiveObject
    {
        [SerializeField] private CeilingFanSpinner targetFan;
        [SerializeField] private DroppingKeyController droppingKey;
        [SerializeField] private Transform rockerVisual;
        [SerializeField] private float dropDelay = 0.85f;

        private bool isSwitchedOn;

        public bool IsSwitchedOn => isSwitchedOn;
        public override string ActionLabel => isSwitchedOn ? "Fan Running (ON)" : "Turn ON Fan";

        public void ConfigureSwitch(CeilingFanSpinner fan, DroppingKeyController keyDropper, Transform rocker = null)
        {
            targetFan = fan;
            droppingKey = keyDropper;
            rockerVisual = rocker;
            objectName = "Wall Fan Switch";
            actionLabel = "Turn ON Fan";
            inspectDescription = "A wall-mounted switch wired to the ceiling fan.";
            canInspect = false;
            maxInteractDistance = 3.2f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (isSwitchedOn)
            {
                UIManager.Instance?.ShowToast("The ceiling fan is already running.", false);
                return;
            }

            isSwitchedOn = true;
            if (rockerVisual != null)
            {
                rockerVisual.localRotation = Quaternion.Euler(-20f, 0f, 0f);
            }
            AudioManager.Instance?.PlaySfx(SfxType.FanStart);
            if (targetFan != null) targetFan.TurnOn();
            UIManager.Instance?.ShowToast("Ceiling fan turned ON!", false);
            UIManager.Instance?.UpdateInteractionPrompt(this);

            StartCoroutine(DelayedDropRoutine());
        }

        private IEnumerator DelayedDropRoutine()
        {
            yield return new WaitForSeconds(dropDelay);
            if (droppingKey != null) droppingKey.TriggerDropOnce();
        }
    }
}
