using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 5 wall clock displaying 08:35 with close-up inspection.
    /// </summary>
    public class WallClockController : InteractiveObject
    {
        [SerializeField] private string displayedTime = "08:35";
        [SerializeField] private TextMeshPro dialTimeText;

        public string DisplayedTime => displayedTime;

        public void ConfigureClock(string timeString, TextMeshPro dialText)
        {
            displayedTime = timeString;
            dialTimeText = dialText;
            objectName = "Antique Wall Clock";
            actionLabel = "Inspect Wall Clock";
            inspectDescription = $"A grand brass wall clock. Its hands are stopped precisely at {displayedTime}.";
            canInspect = true;
            maxInteractDistance = 4.0f;
            inspectOffset = new Vector3(0f, 0.02f, 0.85f);
            if (dialTimeText != null)
            {
                dialTimeText.text = displayedTime;
            }
        }
    }
}
