using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage57CarnivalBooth : InteractiveObject
    {
        [SerializeField] private Stage57CarnivalController controller;
        [SerializeField] private int boothIndex; // 0=Red(Liar), 1=Blue(Alt), 2=Gold(Truth/Target)
        [SerializeField] private string statementText;

        public override string ActionLabel => $"Claim Key at {objectName}";

        public void ConfigureBooth(Stage57CarnivalController ctrl, int idx, string title, string stmt)
        {
            controller = ctrl;
            boothIndex = idx;
            statementText = stmt;
            objectName = title;
            inspectDescription = stmt;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.SelectBooth(boothIndex, statementText);
        }
    }
}
