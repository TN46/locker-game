using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage28ChemicalBottle : InteractiveObject
    {
        [SerializeField] private Stage28ChemicalLabController controller;
        [SerializeField] private string chemicalName = "Sulfur";
        [SerializeField] private Color liquidColor = Color.yellow;

        public string ChemicalName => chemicalName;
        public Color LiquidColor => liquidColor;
        public override string ActionLabel => $"Pour {chemicalName} Reagent";

        public void ConfigureBottle(Stage28ChemicalLabController ctrl, string chemName, Color col, string symbolNote)
        {
            controller = ctrl;
            chemicalName = chemName;
            liquidColor = col;
            objectName = $"{chemName} Reagent Bottle";
            inspectDescription = symbolNote;
            canInspect = true;
            maxInteractDistance = 3.2f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.PourChemical(this);
        }
    }
}
