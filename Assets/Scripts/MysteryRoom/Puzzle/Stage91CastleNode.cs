using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum CastleRole { ChessBoard, RoyalPainting, StoneBlock, CrownJewel }

    public class Stage91CastleNode : InteractiveObject
    {
        [SerializeField] private Stage91CastleController controller;
        [SerializeField] private CastleRole role;
        [SerializeField] private int paramIdx;

        public override string ActionLabel => role switch
        {
            CastleRole.ChessBoard => "Move Royal Queen -> D8#",
            CastleRole.RoyalPainting => $"Inspect {objectName}",
            CastleRole.StoneBlock => $"Slide Stone Block #{paramIdx + 1}",
            _ => $"Socket Jewel #{paramIdx + 1} in Crown"
        };

        public void ConfigureCastleNode(Stage91CastleController ctrl, CastleRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 4.0f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == CastleRole.ChessBoard) controller.SolveRoyalChess();
            else if (role == CastleRole.RoyalPainting) controller.InspectPainting(paramIdx);
            else if (role == CastleRole.StoneBlock) controller.SlideBlock(paramIdx);
            else controller.SocketJewel(paramIdx);
        }
    }
}
