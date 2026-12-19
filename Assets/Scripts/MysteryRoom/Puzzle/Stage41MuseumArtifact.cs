using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage41MuseumArtifact : InteractiveObject
    {
        [SerializeField] private Stage41MuseumController controller;
        [SerializeField] private int chronoIndex; // 0..4 oldest to newest
        [SerializeField] private string eraClue;
        [SerializeField] private Renderer lightRenderer;

        public int ChronoIndex => chronoIndex;
        public string EraClue => eraClue;
        public override string ActionLabel => $"Place Exhibit: {objectName}";

        public void ConfigureArtifact(Stage41MuseumController ctrl, int idx, string title, string clueDesc, Renderer lightRend)
        {
            controller = ctrl;
            chronoIndex = idx;
            eraClue = clueDesc;
            lightRenderer = lightRend;
            objectName = title;
            inspectDescription = clueDesc;
            canInspect = true;
            maxInteractDistance = 3.6f;
        }

        public void SetDisplayLight(Color c)
        {
            if (lightRenderer == null) return;
            Material m = Application.isPlaying ? lightRenderer.material : lightRenderer.sharedMaterial;
            m.color = c;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.SelectArtifactForTimeline(this);
        }
    }
}
