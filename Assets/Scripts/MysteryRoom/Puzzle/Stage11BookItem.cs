using System.Collections;
using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 11 interactive colored numbered book (Red=5, Blue=2, Green=8, Yellow=1, Purple=6).
    /// </summary>
    public class Stage11BookItem : InteractiveObject
    {
        [SerializeField] private Stage11BookshelfController controller;
        [SerializeField] private string bookColor = "Red";
        [SerializeField] private int bookNumber = 5;
        [SerializeField] private TextMeshPro worldNumberText;

        private Vector3 targetLocalPos;

        public string BookColor => bookColor;
        public int BookNumber => bookNumber;

        public override string ActionLabel => controller != null && controller.IsSolved
            ? $"Inspect {bookColor} Book (#{bookNumber})"
            : (controller != null && controller.SelectedBook == this
                ? $"Selected {bookColor} — Tap another to swap"
                : $"Move / Arrange {bookColor} Book");

        public void ConfigureBook(Stage11BookshelfController shelfCtrl, string colorName, int number, TextMeshPro numberTmp)
        {
            controller = shelfCtrl;
            bookColor = colorName;
            bookNumber = number;
            worldNumberText = numberTmp;
            objectName = $"{colorName} Book (#{number})";
            inspectDescription = $"A hardcover {colorName} book marked with number {number}.";
            canInspect = true;
            maxInteractDistance = 3.8f;
            if (worldNumberText != null) worldNumberText.text = number.ToString();
            targetLocalPos = transform.localPosition;
        }

        public void SetTargetLocalPosition(Vector3 localPos)
        {
            targetLocalPos = localPos;
            StopAllCoroutines();
            if (gameObject.activeInHierarchy) StartCoroutine(SlideToLocalRoutine(localPos));
            else transform.localPosition = localPos;
        }

        private IEnumerator SlideToLocalRoutine(Vector3 dst)
        {
            Vector3 src = transform.localPosition;
            float t = 0f;
            while (t < 0.22f)
            {
                t += Time.deltaTime;
                transform.localPosition = Vector3.Lerp(src, dst, Mathf.SmoothStep(0f, 1f, t / 0.22f));
                yield return null;
            }
            transform.localPosition = dst;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null || controller.IsSolved)
            {
                AudioManager.Instance?.PlaySfx(SfxType.BookInspect);
                base.Interact(manager);
                return;
            }
            controller.HandleBookInteract(this);
        }
    }
}
