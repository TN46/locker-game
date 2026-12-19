using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage42PuppetLever : InteractiveObject
    {
        [SerializeField] private Stage42PuppetController controller;
        [SerializeField] private int leverIndex; // 0..2

        public int LeverIndex => leverIndex;
        public override string ActionLabel => $"Pull Stage Lever #{leverIndex + 1}";

        public void ConfigureLever(Stage42PuppetController ctrl, int idx, string nameStr)
        {
            controller = ctrl;
            leverIndex = idx;
            objectName = nameStr;
            canInspect = false;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.PullLever(leverIndex);
        }
    }
}
