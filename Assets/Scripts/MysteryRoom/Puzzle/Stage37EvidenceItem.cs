using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage37EvidenceItem : InteractiveObject
    {
        [SerializeField] private Stage37CrimeBoardController controller;
        [SerializeField] private bool isCrimeBoard;
        [SerializeField] private string evidenceId = "suspect_vance";
        [SerializeField] private string evidenceLabel = "Suspect: Dr. Vance (Muddy Boots Match)";
        [SerializeField] private bool isMisleading;

        public string EvidenceId => evidenceId;
        public string EvidenceLabel => evidenceLabel;
        public bool IsMisleading => isMisleading;
        public override string ActionLabel => isCrimeBoard ? "Open Evidence Board" : $"Catalog {objectName}";

        public void ConfigureEvidence(Stage37CrimeBoardController ctrl, bool board, string id, string dispName, string desc, bool decoy)
        {
            controller = ctrl;
            isCrimeBoard = board;
            evidenceId = id;
            evidenceLabel = desc;
            isMisleading = decoy;
            objectName = dispName;
            inspectDescription = desc;
            canInspect = !board;
            maxInteractDistance = 3.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (isCrimeBoard) controller.OpenEvidenceBoard();
            else controller.DiscoverEvidence(this);
        }
    }
}
