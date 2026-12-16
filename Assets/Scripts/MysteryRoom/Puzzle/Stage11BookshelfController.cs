using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Coordinates Stage 11's 5-book arrangement puzzle, mobile drag/swap UI, and hidden bookshelf compartment reveal.
    /// </summary>
    public class Stage11BookshelfController : MonoBehaviour
    {
        public static readonly string[] TargetOrder = { "Blue", "Yellow", "Red", "Purple", "Green" };

        [SerializeField] private Transform slidingBookshelf;
        [SerializeField] private KeyItem hiddenCompartmentKey;
        [SerializeField] private Vector3 slideOffset = new Vector3(1.25f, 0f, 0f);
        [SerializeField] private List<Stage11BookItem> orderedBooks = new List<Stage11BookItem>();
        [SerializeField] private List<Vector3> slotLocalPositions = new List<Vector3>();

        private GameObject reorderModalPanel;
        private TextMeshProUGUI statusText;
        private Stage11BookItem selectedBook;
        private bool isSolved;
        private Vector3 shelfStartPos;

        public Stage11BookItem SelectedBook => selectedBook;
        public bool IsSolved => isSolved;

        public void ConfigureController(Transform shelf, KeyItem keyItem, List<Stage11BookItem> books, List<Vector3> slots)
        {
            slidingBookshelf = shelf;
            hiddenCompartmentKey = keyItem;
            orderedBooks = books ?? new List<Stage11BookItem>();
            slotLocalPositions = slots ?? new List<Vector3>();
            if (hiddenCompartmentKey != null) hiddenCompartmentKey.SetRevealed(false);
        }

        private void Awake()
        {
            if (slidingBookshelf != null) shelfStartPos = slidingBookshelf.position;
        }

        public string[] GetCurrentColorOrder()
        {
            string[] arr = new string[orderedBooks.Count];
            for (int i = 0; i < orderedBooks.Count; i++) arr[i] = orderedBooks[i] != null ? orderedBooks[i].BookColor : "";
            return arr;
        }

        public void HandleBookInteract(Stage11BookItem book)
        {
            if (isSolved || book == null) return;
            AudioManager.Instance?.PlaySfx(SfxType.BookInspect);
            if (selectedBook == null) { selectedBook = book; OpenMobileReorderModal(); return; }
            if (selectedBook == book) { selectedBook = null; OpenMobileReorderModal(); return; }
            int idxA = orderedBooks.IndexOf(selectedBook);
            int idxB = orderedBooks.IndexOf(book);
            selectedBook = null;
            SwapSlots(idxA, idxB);
        }

        public void SwapSlots(int idxA, int idxB)
        {
            if (isSolved || idxA < 0 || idxB < 0 || idxA >= orderedBooks.Count || idxB >= orderedBooks.Count || idxA == idxB) return;
            Stage11BookItem a = orderedBooks[idxA];
            orderedBooks[idxA] = orderedBooks[idxB];
            orderedBooks[idxB] = a;
            ApplySlotPositions();
            AudioManager.Instance?.PlaySfx(SfxType.BookInspect);
            CheckSolution();
            RefreshModal();
        }

        public void MoveBookToSlot(int fromIdx, int toIdx)
        {
            if (isSolved || fromIdx < 0 || toIdx < 0 || fromIdx >= orderedBooks.Count || toIdx >= orderedBooks.Count || fromIdx == toIdx) return;
            Stage11BookItem moving = orderedBooks[fromIdx];
            orderedBooks.RemoveAt(fromIdx);
            orderedBooks.Insert(toIdx, moving);
            ApplySlotPositions();
            AudioManager.Instance?.PlaySfx(SfxType.BookInspect);
            CheckSolution();
            RefreshModal();
        }

        private void ApplySlotPositions()
        {
            for (int i = 0; i < orderedBooks.Count && i < slotLocalPositions.Count; i++)
            {
                if (orderedBooks[i] != null) orderedBooks[i].SetTargetLocalPosition(slotLocalPositions[i]);
            }
        }

        private void CheckSolution()
        {
            if (isSolved || orderedBooks.Count < TargetOrder.Length) return;
            for (int i = 0; i < TargetOrder.Length; i++)
            {
                if (orderedBooks[i] == null || orderedBooks[i].BookColor != TargetOrder[i]) return;
            }
            isSolved = true;
            selectedBook = null;
            CloseMobileReorderModal();
            StartCoroutine(SlideOpenShelfRoutine());
        }

        private IEnumerator SlideOpenShelfRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.SlideDoor);
            UIManager.Instance?.ShowToast("Click! The secret bookshelf is sliding open!", false, 3.0f);
            if (slidingBookshelf != null)
            {
                Vector3 endPos = shelfStartPos + slideOffset;
                float t = 0f;
                while (t < 1.1f)
                {
                    t += Time.deltaTime;
                    slidingBookshelf.position = Vector3.Lerp(shelfStartPos, endPos, Mathf.SmoothStep(0f, 1f, t / 1.1f));
                    yield return null;
                }
                slidingBookshelf.position = endPos;
            }
            if (hiddenCompartmentKey != null) hiddenCompartmentKey.SetRevealed(true);
            UIManager.Instance?.ShowToast("Secret compartment revealed! Collect the Golden Key.", false, 3.5f);
        }

        public string GetNextWrongStepHint()
        {
            for (int i = 0; i < TargetOrder.Length && i < orderedBooks.Count; i++)
            {
                if (orderedBooks[i] == null || orderedBooks[i].BookColor != TargetOrder[i])
                    return $"Place the {TargetOrder[i]} Book in slot #{i + 1} (Order: Blue → Yellow → Red → Purple → Green).";
            }
            return "Check the hidden compartment behind the bookshelf.";
        }

        public void OpenMobileReorderModal()
        {
            EnsureModalBuilt();
            reorderModalPanel.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            RefreshModal();
        }

        public void CloseMobileReorderModal()
        {
            if (reorderModalPanel != null) reorderModalPanel.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
                GameManager.Instance.SetState(GameState.Playing);
        }

        private void RefreshModal()
        {
            if (reorderModalPanel == null) return;
            for (int i = 0; i < orderedBooks.Count; i++)
            {
                Transform row = reorderModalPanel.transform.Find($"Card/BookSlot_{i}");
                if (row == null) continue;
                var img = row.GetComponent<UnityEngine.UI.Image>();
                var txt = row.GetComponentInChildren<TextMeshProUGUI>();
                Stage11BookItem bk = orderedBooks[i];
                if (img != null && bk != null) img.color = GetBookUiColor(bk.BookColor);
                if (txt != null && bk != null)
                {
                    bool isSel = bk == selectedBook;
                    txt.text = isSel ? $"[SELECTED]\n{bk.BookColor}\n#{bk.BookNumber}" : $"{bk.BookColor}\n#{bk.BookNumber}";
                }
            }
            if (statusText != null)
            {
                statusText.text = selectedBook != null
                    ? $"Selected {selectedBook.BookColor} (#{selectedBook.BookNumber}) — tap destination slot to move/swap!"
                    : "Tap any book, then tap another slot to arrange Left → Right.";
            }
        }

        private void EnsureModalBuilt()
        {
            if (reorderModalPanel != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            reorderModalPanel = new GameObject("Stage11BookOrderPanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            reorderModalPanel.transform.SetParent(canvas.transform, false);
            var rootRt = reorderModalPanel.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero; rootRt.anchorMax = Vector2.one; rootRt.offsetMin = Vector2.zero; rootRt.offsetMax = Vector2.zero;
            reorderModalPanel.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(reorderModalPanel.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(980f, 430f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(card.transform, false);
            var tRt = titleGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.05f, 0.78f); tRt.anchorMax = new Vector2(0.95f, 0.94f); tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            var title = titleGo.GetComponent<TextMeshProUGUI>();
            title.text = "ARRANGE ANTIQUE BOOKS (LEFT TO RIGHT)";
            title.fontSize = 28f; title.color = Palette.BrassAccent; title.alignment = TextAlignmentOptions.Center;

            var statusGo = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            statusGo.transform.SetParent(card.transform, false);
            var sRt = statusGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.05f, 0.64f); sRt.anchorMax = new Vector2(0.95f, 0.76f); sRt.offsetMin = Vector2.zero; sRt.offsetMax = Vector2.zero;
            statusText = statusGo.GetComponent<TextMeshProUGUI>();
            statusText.fontSize = 20f; statusText.color = Palette.IvoryText; statusText.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 5; i++)
            {
                int slotIdx = i;
                var btnGo = new GameObject($"BookSlot_{i}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
                btnGo.transform.SetParent(card.transform, false);
                var bRt = btnGo.GetComponent<RectTransform>();
                bRt.anchoredPosition = new Vector2((i - 2) * 180f, -18f);
                bRt.sizeDelta = new Vector2(160f, 160f);

                var lblGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
                lblGo.transform.SetParent(btnGo.transform, false);
                var lRt = lblGo.GetComponent<RectTransform>();
                lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one; lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
                var lbl = lblGo.GetComponent<TextMeshProUGUI>();
                lbl.fontSize = 20f; lbl.color = Color.white; lbl.alignment = TextAlignmentOptions.Center;

                btnGo.GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (slotIdx >= orderedBooks.Count) return;
                    if (selectedBook == null) { selectedBook = orderedBooks[slotIdx]; RefreshModal(); }
                    else { int from = orderedBooks.IndexOf(selectedBook); selectedBook = null; SwapSlots(from, slotIdx); }
                });
            }

            var closeGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            closeGo.transform.SetParent(card.transform, false);
            closeGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -162f);
            closeGo.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 54f);
            closeGo.GetComponent<UnityEngine.UI.Image>().color = Palette.SlateSurface;
            var clTxtGo = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
            clTxtGo.transform.SetParent(closeGo.transform, false);
            var ctRt = clTxtGo.GetComponent<RectTransform>();
            ctRt.anchorMin = Vector2.zero; ctRt.anchorMax = Vector2.one; ctRt.offsetMin = Vector2.zero; ctRt.offsetMax = Vector2.zero;
            var clTxt = clTxtGo.GetComponent<TextMeshProUGUI>();
            clTxt.text = "CLOSE"; clTxt.fontSize = 22f; clTxt.color = Palette.IvoryText; clTxt.alignment = TextAlignmentOptions.Center;
            closeGo.GetComponent<Button>().onClick.AddListener(CloseMobileReorderModal);
        }

        private static Color GetBookUiColor(string c)
        {
            switch (c)
            {
                case "Red": return Palette.BookRed;
                case "Blue": return Palette.BookBlue;
                case "Green": return Palette.BookGreen;
                case "Yellow": return Palette.BookYellow;
                case "Purple": return Palette.BookPurple;
                default: return Palette.SlateSurface;
            }
        }
    }
}
