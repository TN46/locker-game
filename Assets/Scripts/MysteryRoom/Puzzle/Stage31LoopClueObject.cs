using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage31LoopClueObject : InteractiveObject
    {
        [SerializeField] private Stage31TimeLoopController controller;
        [SerializeField] private int requiredPhase = 1; // 1, 2, or 3
        [SerializeField] private int clueSlotIndex = 0; // 0, 1, 2
        [SerializeField] private string clueDigits = "38";
        [SerializeField] private TextMeshPro worldLabel;

        public int RequiredPhase => requiredPhase;
        public int ClueSlotIndex => clueSlotIndex;
        public string ClueDigits => clueDigits;

        public override string ActionLabel => controller != null && controller.CurrentPhase == requiredPhase
            ? $"Record Loop {requiredPhase} Clue"
            : $"Locked Until Loop {requiredPhase}";

        public void ConfigureLoopClue(Stage31TimeLoopController ctrl, int phase, int slotIdx, string digits, TextMeshPro lbl)
        {
            controller = ctrl;
            requiredPhase = phase;
            clueSlotIndex = slotIdx;
            clueDigits = digits;
            worldLabel = lbl;
            objectName = $"Temporal Relic #{phase}";
            canInspect = false;
            maxInteractDistance = 3.5f;
        }

        public void UpdatePhaseVisibility(int activePhase)
        {
            bool visible = activePhase == requiredPhase;
            gameObject.SetActive(visible);
            if (worldLabel != null && visible) worldLabel.text = $"LOOP {requiredPhase}: {clueDigits}";
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.DiscoverLoopClue(this);
        }
    }
}
