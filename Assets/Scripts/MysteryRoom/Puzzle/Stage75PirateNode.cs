using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum PirateRole { MapTable, SecretFloorPlank, PirateCannon, HangingTarget }

    public class Stage75PirateNode : InteractiveObject
    {
        [SerializeField] private Stage75PirateController controller;
        [SerializeField] private PirateRole role;
        [SerializeField] private int targetIndex;

        public override string ActionLabel => role switch
        {
            PirateRole.MapTable => "Assemble Treasure Map Pieces",
            PirateRole.SecretFloorPlank => "Lift Captain's Loose Plank",
            PirateRole.PirateCannon => "Aim & Fire Pirate Cannon",
            _ => $"Fire Cannon at {objectName}"
        };

        public void ConfigurePirateNode(Stage75PirateController ctrl, PirateRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            targetIndex = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 5.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == PirateRole.MapTable) controller.AssembleMap();
            else if (role == PirateRole.SecretFloorPlank) controller.OpenLoosePlank();
            else if (role == PirateRole.PirateCannon) controller.AimCannonCycle();
            else controller.FireCannonAtTarget(targetIndex);
        }
    }
}
