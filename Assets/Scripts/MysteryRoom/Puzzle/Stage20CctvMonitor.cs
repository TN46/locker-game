using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage20CctvMonitor : InteractiveObject
    {
        [SerializeField] private Stage20SecurityController controller;
        [SerializeField] private int defaultCameraIndex = 1;

        public override string ActionLabel => "Inspect CCTV Feeds";

        public void ConfigureMonitor(Stage20SecurityController ctrl, int camIdx)
        {
            controller = ctrl; defaultCameraIndex = Mathf.Clamp(camIdx, 1, 4);
            objectName = $"CCTV Monitor #{defaultCameraIndex}"; canInspect = false; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager) => controller?.OpenCctvFeed(defaultCameraIndex);
    }
}
