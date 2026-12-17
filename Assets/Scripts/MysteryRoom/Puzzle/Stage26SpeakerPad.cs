using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage26SpeakerPad : InteractiveObject
    {
        [SerializeField] private Stage26SoundDetectiveController controller;
        [SerializeField] private int speakerIndex; // -1 = playback recorder, 0..3 = speakers
        [SerializeField] private Renderer ledRenderer;

        public int SpeakerIndex => speakerIndex;
        public override string ActionLabel => speakerIndex < 0 ? "Play Clue Recording" : $"Activate Speaker {speakerIndex + 1}";

        public void ConfigureSpeaker(Stage26SoundDetectiveController ctrl, int idx, Renderer led)
        {
            controller = ctrl;
            speakerIndex = idx;
            ledRenderer = led;
            objectName = idx < 0 ? "Reel Tape Recorder" : $"Speaker #{idx + 1}";
            canInspect = false;
            maxInteractDistance = 3.5f;
        }

        public void FlashLed(Color c)
        {
            if (ledRenderer == null) return;
            Material m = Application.isPlaying ? ledRenderer.material : ledRenderer.sharedMaterial;
            m.color = c;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (speakerIndex < 0) controller.PlayRecording();
            else controller.PressSpeaker(speakerIndex);
        }
    }
}
