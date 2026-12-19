using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum ForgeRole { Furnace, Anvil, QuenchTank }

    public class Stage58BlacksmithNode : InteractiveObject
    {
        [SerializeField] private Stage58BlacksmithController controller;
        [SerializeField] private ForgeRole role;

        public override string ActionLabel => role switch
        {
            ForgeRole.Furnace => "Smelt Ore in Furnace",
            ForgeRole.Anvil => "Hammer Key Blank on Anvil",
            _ => "Quench Hot Key in Water"
        };

        public void ConfigureForgeNode(Stage58BlacksmithController ctrl, ForgeRole r, string title, string desc)
        {
            controller = ctrl;
            role = r;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == ForgeRole.Furnace) controller.SmeltInFurnace();
            else if (role == ForgeRole.Anvil) controller.HammerAnvil();
            else controller.QuenchInWater();
        }
    }
}
