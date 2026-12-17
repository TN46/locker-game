using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum MansionNodeType
    {
        Wing1AncientRune,
        Wing2CrystalPrism,
        Wing3GearDial,
        CentralVaultPedestal
    }

    public class Stage40MansionNode : InteractiveObject
    {
        [SerializeField] private Stage40MansionController controller;
        [SerializeField] private MansionNodeType nodeType;
        [SerializeField] private int index;

        public MansionNodeType NodeType => nodeType;
        public int Index => index;

        public override string ActionLabel => nodeType switch
        {
            MansionNodeType.Wing1AncientRune => $"Activate Ancient Wing Seal #{index + 1}",
            MansionNodeType.Wing2CrystalPrism => "Align Crystal Reflection Prism",
            MansionNodeType.Wing3GearDial => "Turn Clockwork Wing Mechanism",
            _ => "Place 4 Artifacts on Grand Pedestal"
        };

        public void ConfigureNode(Stage40MansionController ctrl, MansionNodeType type, int idx, string dispName)
        {
            controller = ctrl;
            nodeType = type;
            index = idx;
            objectName = dispName;
            canInspect = false;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.HandleNodeInteraction(this);
        }
    }
}
