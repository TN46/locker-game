using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum KeyMakerRole { MetalFragment, FurnaceTemp, PourMold, AnvilHammer }

    public class Stage84KeyMakerNode : InteractiveObject
    {
        [SerializeField] private Stage84KeyMakerController controller;
        [SerializeField] private KeyMakerRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            KeyMakerRole.MetalFragment => $"Rotate Metal Fragment #{paramIdx + 1}",
            KeyMakerRole.FurnaceTemp => "Adjust Furnace Temperature",
            KeyMakerRole.PourMold => "Pour Molten Iron into Mold",
            _ => $"Hammer Anvil Zone: {objectName}"
        };

        public void ConfigureMakerNode(Stage84KeyMakerController ctrl, KeyMakerRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == KeyMakerRole.MetalFragment) controller.RotateFragment(paramIdx);
            else if (role == KeyMakerRole.FurnaceTemp) controller.StepTemperature();
            else if (role == KeyMakerRole.PourMold) controller.PourMoltenMold();
            else controller.HammerZone(paramIdx);
        }
    }
}
