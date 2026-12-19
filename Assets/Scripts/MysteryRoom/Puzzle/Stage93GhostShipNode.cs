using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum GhostShipRole { NavigationCoords, ShipHelm, EngineValve, SeaInstrument }

    public class Stage93GhostShipNode : InteractiveObject
    {
        [SerializeField] private Stage93GhostShipController controller;
        [SerializeField] private GhostShipRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            GhostShipRole.NavigationCoords => "Plot Captain's Coordinates (42°N, 19°W)",
            GhostShipRole.ShipHelm => "Turn Ship Steering Wheel (+90°)",
            GhostShipRole.EngineValve => $"Turn Engine Valve #{paramIdx + 1}",
            _ => $"Play Sea Note #{paramIdx + 1}"
        };

        public void ConfigureShipNode(Stage93GhostShipController ctrl, GhostShipRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == GhostShipRole.NavigationCoords) controller.PlotCoordinates();
            else if (role == GhostShipRole.ShipHelm) controller.TurnHelm();
            else if (role == GhostShipRole.EngineValve) controller.ToggleValve(paramIdx);
            else controller.PlaySeaNote(paramIdx);
        }
    }
}
