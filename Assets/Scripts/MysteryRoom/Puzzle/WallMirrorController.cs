using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 8 wall mirror displaying a mirror-reversed 4-digit clue ("1385" -> reverse "5831").
    /// </summary>
    public class WallMirrorController : InteractiveObject
    {
        [SerializeField] private string reversedClue = "1385";
        [SerializeField] private TextMeshPro mirrorWorldText;

        public string ReversedClue => reversedClue;

        public void ConfigureMirror(string displayedReversed, TextMeshPro worldText)
        {
            reversedClue = displayedReversed;
            mirrorWorldText = worldText;
            objectName = "Ornate Wall Mirror";
            actionLabel = "Inspect Mirror";
            inspectDescription = $"Look closely at the mirror's reflection: etched across the glass in reverse is '{reversedClue}'.\n\"Things are not always what they appear to be. Look carefully at the reflection.\"";
            canInspect = true;
            maxInteractDistance = 3.8f;
            inspectOffset = new Vector3(0f, 0.05f, 1.05f);
            if (mirrorWorldText != null)
            {
                mirrorWorldText.text = reversedClue;
            }
        }
    }
}
