using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum MazeRole { MovingWallGate, SafeTile, MirrorRoute }

    public class Stage97MazeNode : InteractiveObject
    {
        [SerializeField] private Stage97MazeController controller;
        [SerializeField] private MazeRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            MazeRole.MovingWallGate => $"Pass Shifting Maze Gate #{paramIdx + 1}",
            MazeRole.SafeTile => $"Step Pressure Tile #{paramIdx + 1}",
            _ => $"Inspect Mirror Route #{paramIdx + 1}"
        };

        public void ConfigureMazeNode(Stage97MazeController ctrl, MazeRole r, int idx, string title, string desc)
        {
            controller = ctrl; role = r; paramIdx = idx; objectName = title; inspectDescription = desc; canInspect = true; maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == MazeRole.MovingWallGate) controller.AdvanceMazeGate(paramIdx);
            else if (role == MazeRole.SafeTile) controller.StepTrapTile(paramIdx);
            else controller.FollowMirrorRoute(paramIdx);
        }
    }
}
