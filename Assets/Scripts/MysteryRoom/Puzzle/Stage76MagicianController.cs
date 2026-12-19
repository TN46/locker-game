using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage76MagicianController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage76_k1";
        public const string Key2Id = "key_stage76_k2";
        public static readonly string[] CardNames = { "Ace", "King", "Queen", "Jack", "Joker" };

        [SerializeField] private Transform[] magicBoxes = new Transform[3];
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;

        // Cards start [Ace, King, Queen, Jack, Joker], after shuffle Queen is placed at slot 3 (4th card)
        private bool cardsShuffled;
        private bool cardSolved;
        private bool boxesShuffled;
        private bool boxAnimating;
        private int winningBoxSlot = 2; // Final winning box index after visual swaps
        private bool boxSolved;
        private TextMeshProUGUI hudTxt;
        private GameObject cardModal;
        private TextMeshProUGUI cardStatusTxt;

        public bool CardSolved => cardSolved;
        public bool BoxSolved => boxSolved;

        public void ConfigureMagician(Transform[] boxes, KeyItem k1, KeyItem k2)
        {
            magicBoxes = boxes;
            key1Item = k1;
            key2Item = k2;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(76))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(76, "cards")) { cardSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(76, "boxes")) { boxSolved = true; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void OpenCardTrick()
        {
            if (cardModal != null) cardModal.SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.CardFlip);
        }

        public void ShuffleCards()
        {
            if (cardSolved) return;
            cardsShuffled = true;
            AudioManager.Instance?.PlaySfx(SfxType.CardFlip);
            if (cardStatusTxt != null) cardStatusTxt.text = "Swapped #3<->#4! Find the QUEEN of Hearts:";
            UIManager.Instance?.ShowToast("Cards Shuffled (Slot 3 moved to Slot 4)! Pick the QUEEN!", false, 2.6f);
        }

        public bool GuessCardSlot(int slotIdx)
        {
            if (cardSolved) return true;
            if (!cardsShuffled)
            {
                UIManager.Instance?.ShowToast("Memorize: [Ace, King, Queen, Jack, Joker] then press SHUFFLE!", false, 2.2f);
                return false;
            }
            AudioManager.Instance?.PlaySfx(SfxType.CardFlip);
            if (slotIdx == 3)
            {
                cardSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(76, "cards");
                if (key1Item != null) key1Item.SetRevealed(true);
                if (cardModal != null) cardModal.SetActive(false);
                AudioManager.Instance?.PlaySfx(SfxType.MagicChime);
                UIManager.Instance?.ShowToast("Magician Applauds! Velvet Drawer Opened -> Key #1!", false, 3.6f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Not the Queen! Follow #3 swapping to #4 and try again.", true, 2.2f);
            return false;
        }

        public void StartBoxShuffle()
        {
            if (boxSolved || boxAnimating) return;
            if (!Application.isPlaying) { boxesShuffled = true; return; }
            StartCoroutine(ShuffleBoxesRoutine());
        }

        public void InstantShuffleBoxesForTest()
        {
            boxesShuffled = true;
            winningBoxSlot = 2;
        }

        private IEnumerator ShuffleBoxesRoutine()
        {
            boxAnimating = true;
            UIManager.Instance?.ShowToast("Watch Key #2 enter Box #2 (Center) -> shuffling...", false, 2.2f);
            AudioManager.Instance?.PlaySfx(SfxType.MagicChime);
            yield return new WaitForSeconds(0.4f);

            // Swap Box 1 -> Box 2 visibly
            if (magicBoxes != null && magicBoxes.Length >= 3 && magicBoxes[1] != null && magicBoxes[2] != null)
            {
                Vector3 p1 = magicBoxes[1].position;
                Vector3 p2 = magicBoxes[2].position;
                float t = 0f;
                while (t < 0.45f)
                {
                    t += Time.deltaTime;
                    float u = Mathf.Clamp01(t / 0.45f);
                    magicBoxes[1].position = Vector3.Lerp(p1, p2, u);
                    magicBoxes[2].position = Vector3.Lerp(p2, p1, u);
                    yield return null;
                }
            }
            boxesShuffled = true;
            winningBoxSlot = 2;
            boxAnimating = false;
            UIManager.Instance?.ShowToast("Boxes Stopped! Tap the Magic Box hiding Key #2!", false, 2.6f);
            RefreshUi();
        }

        public bool PickMagicBox(int boxIdx)
        {
            if (boxSolved) return true;
            if (!boxesShuffled)
            {
                StartBoxShuffle();
                return false;
            }
            AudioManager.Instance?.PlaySfx(SfxType.CardFlip);
            if (boxIdx == winningBoxSlot)
            {
                boxSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(76, "boxes");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.MagicChime);
                UIManager.Instance?.ShowToast("Voila! Key #2 Appeared Inside Box #3!", false, 3.6f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Empty Hat Box! Watch carefully where the Center box slid.", true, 2.2f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!cardSolved)
            {
                if (level == 1) return "Play the 5-card memory trick on the Magician's Table.";
                return level == 2 ? "Press SHUFFLE in the Card Trick and track where Slot 3 (Queen) swaps." : "Pick Card Slot #4 (Queen) after shuffling.";
            }
            if (!boxSolved)
            {
                if (!boxesShuffled) return "Press WATCH BOXES / touch a Magic Box to start the illusion.";
                return level == 2 ? "Track the center box as it slides to the right." : "Select Magic Box #3 (Right slot).";
            }
            return "Insert both Magician Keys into the Purple & Gold Vault's two keyholes.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"CARD TRICK: {(cardSolved ? "Key #1 Found" : "Unsolved")} | SHELL BOXES: {(boxSolved ? "Key #2 Found" : (boxesShuffled ? "Pick Box" : "Watch Illusion"))}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage76HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.13f, 0.07f, 0.17f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.MagicianPlum;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "CardBtn", new Vector2(-135f, -34f), new Vector2(220f, 52f), "5-CARD MEMORY", OpenCardTrick);
            MakeBtn(card.transform, "BoxBtn", new Vector2(135f, -34f), new Vector2(220f, 52f), "SHUFFLE BOXES", StartBoxShuffle);

            cardModal = new GameObject("Stage76CardModal", typeof(RectTransform), typeof(Image));
            cardModal.transform.SetParent(c.transform, false);
            var crt = cardModal.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f); crt.anchorMax = new Vector2(0.5f, 0.5f); crt.sizeDelta = new Vector2(660f, 360f);
            cardModal.GetComponent<Image>().color = new Color(0.13f, 0.06f, 0.16f, 0.96f);
            cardModal.AddComponent<Outline>().effectColor = Palette.BrassHighlight;

            var ct = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            ct.transform.SetParent(cardModal.transform, false);
            var ctr = ct.GetComponent<RectTransform>(); ctr.anchorMin = new Vector2(0.05f, 0.66f); ctr.anchorMax = new Vector2(0.95f, 0.94f); ctr.offsetMin = Vector2.zero; ctr.offsetMax = Vector2.zero;
            cardStatusTxt = ct.GetComponent<TextMeshProUGUI>(); cardStatusTxt.text = "Order: #1 Ace | #2 King | #3 QUEEN | #4 Jack | #5 Joker";
            cardStatusTxt.fontSize = 19f; cardStatusTxt.fontStyle = FontStyles.Bold; cardStatusTxt.color = Palette.BrassHighlight; cardStatusTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 5; i++)
            {
                int slot = i;
                MakeBtn(cardModal.transform, $"Slot_{i}", new Vector2(-240f + i * 120f, -10f), new Vector2(106f, 84f), $"CARD\n#{i + 1}", () => GuessCardSlot(slot));
            }
            MakeBtn(cardModal.transform, "ShuffleBtn", new Vector2(-115f, -125f), new Vector2(200f, 54f), "SHUFFLE", ShuffleCards);
            MakeBtn(cardModal.transform, "CloseBtn", new Vector2(115f, -125f), new Vector2(180f, 54f), "CLOSE", () => cardModal.SetActive(false));
            cardModal.SetActive(false);
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.24f, 0.14f, 0.30f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
