using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Physical clue note in the 3D scene with world-space text and close-up inspection.
    /// </summary>
    public class ClueObject : InteractiveObject
    {
        [SerializeField] private TextMeshPro worldText;

        public void ConfigureClue(string title, string worldLabel, string fullDescription, TextMeshPro textMesh)
        {
            objectName = title;
            actionLabel = $"Read {title}";
            inspectDescription = fullDescription;
            worldText = textMesh;
            canInspect = true;
            maxInteractDistance = 3.2f;
            inspectOffset = new Vector3(0f, 0.25f, 0.55f);
            if (worldText != null)
            {
                worldText.text = worldLabel;
            }
        }
    }
}
