using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage29TrainLuggage : InteractiveObject
    {
        [SerializeField] private Stage29TrainController controller;
        [SerializeField] private bool isBrakeConsole;

        public bool IsBrakeConsole => isBrakeConsole;
        public override string ActionLabel => isBrakeConsole
            ? (controller != null && controller.TrainStopped ? "Train Halted" : "Operate Emergency Brake")
            : (controller != null && controller.LuggageOpened ? "Luggage Opened" : "Unlock Suitcase (3-Digit)");

        public void ConfigureTrainObject(Stage29TrainController ctrl, bool brakeConsole)
        {
            controller = ctrl;
            isBrakeConsole = brakeConsole;
            objectName = brakeConsole ? "Locomotive Brake Panel" : "Locked Leather Suitcase";
            canInspect = false;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (isBrakeConsole) controller.TryActivateBrake();
            else controller.OpenLuggagePrompt();
        }
    }
}
