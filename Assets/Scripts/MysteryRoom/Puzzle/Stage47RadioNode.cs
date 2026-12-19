using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage47RadioNode : InteractiveObject
    {
        [SerializeField] private Stage47RadioController controller;
        [SerializeField] private int actionMode; // 0 = Step down, 1 = Step up, 2 = Lock frequency

        public override string ActionLabel => actionMode switch
        {
            0 => "Tune Frequency Down (-)",
            1 => "Tune Frequency Up (+)",
            _ => "Lock Radio Frequency"
        };

        public void ConfigureRadioNode(Stage47RadioController ctrl, int mode, string title, string desc)
        {
            controller = ctrl;
            actionMode = mode;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (actionMode == 0) controller.StepFrequency(-1);
            else if (actionMode == 1) controller.StepFrequency(1);
            else controller.LockCurrentFrequency();
        }
    }
}
