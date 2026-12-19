using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum SpaceNodeRole { PlanetHolo, GravityPod, CircuitWire }

    public class Stage88SpaceNode : InteractiveObject
    {
        [SerializeField] private Stage88SpaceController controller;
        [SerializeField] private SpaceNodeRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            SpaceNodeRole.PlanetHolo => $"Select Planet: {objectName}",
            SpaceNodeRole.GravityPod => "Align Zero-G Floating Cores",
            _ => $"Rotate Circuit Node #{paramIdx + 1}"
        };

        public void ConfigureSpaceNode(Stage88SpaceController ctrl, SpaceNodeRole r, int idx, string title, string desc)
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
            if (role == SpaceNodeRole.PlanetHolo) controller.SelectPlanet(paramIdx);
            else if (role == SpaceNodeRole.GravityPod) controller.AlignZeroGCores(1);
            else controller.RotateCircuit(paramIdx);
        }
    }
}
