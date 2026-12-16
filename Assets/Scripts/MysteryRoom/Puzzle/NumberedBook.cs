using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 7 interactive numbered book that can be pulled out, swapped/arranged with other books on the shelf,
    /// and inspected up close to read its color and number.
    /// </summary>
    public class NumberedBook : InteractiveObject
    {
        private static NumberedBook selectedBook;

        [SerializeField] private string bookColorName = "Red";
        [SerializeField] private int bookNumber = 4;
        [SerializeField] private TextMeshPro worldNumberText;
        [SerializeField] private Vector3 pullOutOffset = new Vector3(0.16f, 0f, 0f);

        private Vector3 baseShelfPosition;
        private bool isPulledOut;
        private bool isAnimating;

        public string BookColorName => bookColorName;
        public int BookNumber => bookNumber;
        public bool IsPulledOut => isPulledOut;
        public Vector3 BaseShelfPosition => baseShelfPosition;
        public static NumberedBook SelectedBook => selectedBook;

        public override string ActionLabel
        {
            get
            {
                if (isPulledOut) return $"Inspect {bookColorName} Book";
                if (selectedBook != null && selectedBook != this)
                    return $"Swap {selectedBook.bookColorName} <-> {bookColorName}";
                return $"Move / Select {bookColorName} Book";
            }
        }

        protected override void Awake()
        {
            base.Awake();
            baseShelfPosition = transform.position;
        }

        private void OnDisable()
        {
            if (selectedBook == this) selectedBook = null;
        }

        private void OnDestroy()
        {
            if (selectedBook == this) selectedBook = null;
        }

        public void ConfigureBook(string colorName, int number, TextMeshPro numberLabel)
        {
            bookColorName = colorName;
            bookNumber = number;
            worldNumberText = numberLabel;
            objectName = $"{colorName} Book";
            actionLabel = $"Move / Select {colorName} Book";
            inspectDescription = $"A hardcover {colorName} book stamped with the number {number}.";
            canInspect = true;
            maxInteractDistance = 3.6f;
            inspectOffset = new Vector3(0f, 0.14f, 0.55f);
            if (worldNumberText != null)
            {
                worldNumberText.text = number.ToString();
            }
        }

        public override void Interact(InteractionManager manager)
        {
            if (isAnimating) return;

            AudioManager.Instance?.PlaySfx(SfxType.BookInspect);

            // Second tap on the SAME pulled-out book -> tuck back & zoom inspect
            if (selectedBook == this && isPulledOut)
            {
                StartCoroutine(TuckAndInspectRoutine(manager));
                return;
            }

            // Tap ANOTHER book while one is pulled out -> swap their shelf positions!
            if (selectedBook != null && selectedBook != this)
            {
                NumberedBook other = selectedBook;
                if (!other.isAnimating)
                {
                    StartCoroutine(SwapWithBookRoutine(other));
                    return;
                }
            }

            // First tap -> pull this book forward cleanly on the shelf
            StartCoroutine(PullOutRoutine());
        }

        private IEnumerator PullOutRoutine()
        {
            isAnimating = true;
            selectedBook = this;
            Vector3 from = transform.position;
            Vector3 to = baseShelfPosition + pullOutOffset;

            float t = 0f;
            const float dur = 0.22f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / dur));
                transform.position = Vector3.Lerp(from, to, u);
                yield return null;
            }

            transform.position = to;
            isPulledOut = true;
            isAnimating = false;
            ApplyHighlight(Palette.BrassHighlight * 0.18f);
            UIManager.Instance?.ShowToast($"{bookColorName} Book (#{bookNumber}) pulled out — tap another book to swap, or tap again to inspect.", false, 3.2f);
            UIManager.Instance?.UpdateInteractionPrompt(InteractionManager.Instance?.CurrentTarget);
        }

        private IEnumerator TuckAndInspectRoutine(InteractionManager manager)
        {
            isAnimating = true;
            selectedBook = null;
            Vector3 from = transform.position;
            Vector3 to = baseShelfPosition;

            float t = 0f;
            const float dur = 0.18f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / dur));
                transform.position = Vector3.Lerp(from, to, u);
                yield return null;
            }

            transform.position = to;
            isPulledOut = false;
            isAnimating = false;
            ApplyHighlight(Color.black);
            base.Interact(manager);
        }

        private IEnumerator SwapWithBookRoutine(NumberedBook other)
        {
            isAnimating = true;
            other.isAnimating = true;
            selectedBook = null;

            Vector3 myStart = transform.position;
            Vector3 otherStart = other.transform.position;
            Vector3 myNewBase = other.baseShelfPosition;
            Vector3 otherNewBase = baseShelfPosition;

            baseShelfPosition = myNewBase;
            other.baseShelfPosition = otherNewBase;

            float t = 0f;
            const float dur = 0.32f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / dur));
                float arc = Mathf.Sin(u * Mathf.PI) * 0.08f;

                Vector3 pA = Vector3.Lerp(myStart, myNewBase, u);
                pA.x += arc * 0.5f;
                pA.y += arc * 0.35f;
                transform.position = pA;

                Vector3 pB = Vector3.Lerp(otherStart, otherNewBase, u);
                pB.x += 0.14f * (1f - u) + arc;
                transform.position = pA;
                other.transform.position = pB;
                yield return null;
            }

            transform.position = myNewBase;
            other.transform.position = otherNewBase;
            isPulledOut = false;
            other.isPulledOut = false;
            isAnimating = false;
            other.isAnimating = false;
            ApplyHighlight(Color.black);
            other.ApplyHighlight(Color.black);

            if (IsArrangedYellowRedGreenBlue())
            {
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("Books arranged: Yellow (9) → Red (4) → Green (2) → Blue (7)! Code: 9247", false, 4.0f);
            }
            else
            {
                UIManager.Instance?.ShowToast($"Swapped {other.bookColorName} Book (#{other.bookNumber}) ↔ {bookColorName} Book (#{bookNumber}).", false, 2.4f);
            }
            UIManager.Instance?.UpdateInteractionPrompt(InteractionManager.Instance?.CurrentTarget);
        }

        /// <summary>
        /// Checks whether the four Stage 7 books sit in Yellow -> Red -> Green -> Blue order along the shelf.
        /// </summary>
        public static bool IsArrangedYellowRedGreenBlue()
        {
            NumberedBook[] all = FindObjectsByType<NumberedBook>(FindObjectsSortMode.None);
            if (all.Length < 4) return false;

            List<NumberedBook> sorted = new List<NumberedBook>(all);
            sorted.Sort((a, b) => a.baseShelfPosition.z.CompareTo(b.baseShelfPosition.z));

            bool forward = sorted[0].bookColorName == "Yellow" &&
                           sorted[1].bookColorName == "Red" &&
                           sorted[2].bookColorName == "Green" &&
                           sorted[3].bookColorName == "Blue";

            bool reverse = sorted[3].bookColorName == "Yellow" &&
                           sorted[2].bookColorName == "Red" &&
                           sorted[1].bookColorName == "Green" &&
                           sorted[0].bookColorName == "Blue";

            return forward || reverse;
        }
    }
}
