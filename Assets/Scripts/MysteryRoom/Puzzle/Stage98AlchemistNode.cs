using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum AlchFinalRole { Scale, PotionBottle, WallRune, MechanicalRing }

    public class Stage98AlchemistNode : InteractiveObject
    {
        [SerializeField] private Stage98AlchemistController controller;
        [SerializeField] private AlchFinalRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            AlchFinalRole.Scale => "Balance Alchemist Scale (24g)",
            AlchFinalRole.PotionBottle => $"Pour Potion Bottle #{paramIdx + 1}",
            AlchFinalRole.WallRune => $"Decode Wall Rune #{paramIdx + 1}",
            _ => $"Rotate Ring #{paramIdx + 1}"
        };

        public void ConfigureAlchNode(Stage98AlchemistController ctrl, AlchFinalRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == AlchFinalRole.Scale) controller.StepScale();
            else if (role == AlchFinalRole.PotionBottle) controller.PourLiquid(paramIdx);
            else if (role == AlchFinalRole.WallRune) controller.TapRune(paramIdx);
            else controller.RotateRing(paramIdx);
        }
    }
}
