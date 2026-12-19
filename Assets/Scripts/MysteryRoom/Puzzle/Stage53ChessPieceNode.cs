using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage53ChessPieceNode : InteractiveObject
    {
        [SerializeField] private Stage53ChessmasterController controller;
        [SerializeField] private int pieceIndex; // 0=Rook->H5, 1=Queen->G7, 2=Bishop(wrong), 3=Knight(wrong)

        public override string ActionLabel => $"Move {objectName}";

        public void ConfigurePiece(Stage53ChessmasterController ctrl, int idx, string title, string desc)
        {
            controller = ctrl;
            pieceIndex = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.PlayPieceMove(pieceIndex);
        }
    }
}
