using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage44GreenhouseNode : InteractiveObject
    {
        [SerializeField] private Stage44GreenhouseController controller;
        [SerializeField] private int actionIndex; // 0=PlantSeed, 1=Water, 2=Fertilizer, 3=SunLamp

        public int ActionIndex => actionIndex;
        public override string ActionLabel => actionIndex switch
        {
            0 => "Plant Shadow-Fern Seed",
            1 => "Pour Botanical Water",
            2 => "Apply Mineral Fertilizer",
            _ => "Activate UV Sun Lamp"
        };

        public void ConfigureBotanyControl(Stage44GreenhouseController ctrl, int idx, string dispName)
        {
            controller = ctrl;
            actionIndex = idx;
            objectName = dispName;
            canInspect = false;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.ApplyCareStep(actionIndex);
        }
    }
}
