using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage59InscriptionNode : InteractiveObject
    {
        [SerializeField] private Stage59LanguageController controller;
        [SerializeField] private int tabletIdx; // Target order: 1 ("SUN") -> 0 ("RISES") -> 2 ("UNDER MOON")
        [SerializeField] private string decodedWord;

        public override string ActionLabel => $"Activate Tablet: {decodedWord}";

        public void ConfigureTablet(Stage59LanguageController ctrl, int idx, string title, string glyphClue, string word)
        {
            controller = ctrl;
            tabletIdx = idx;
            decodedWord = word;
            objectName = title;
            inspectDescription = glyphClue;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.ActivateInscription(tabletIdx);
        }
    }
}
