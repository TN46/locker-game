using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage83ArchiveController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage83_k1";
        public const string Key2Id = "key_stage83_k2";
        public const string Key3Id = "key_stage83_k3";
        public const string FinalVaultCode = "8392";
        private static readonly string[] PoseNames = { "North", "East", "West -> East -> North" };

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;
        [SerializeField] private PasswordLockController postKeyKeypad;

        private bool scrollRead;
        private bool boxSolved;
        private bool bookSolved;
        private int statuePose; // Target 2 ("West -> East -> North")
        private bool statueSolved;
        private TextMeshProUGUI hudTxt;

        public bool BoxSolved => boxSolved;
        public bool BookSolved => bookSolved;
        public bool StatueSolved => statueSolved;

        public void ConfigureArchive(KeyItem k1, KeyItem k2, KeyItem k3, PasswordLockController finalPad)
        {
            key1Item = k1;
            key2Item = k2;
            key3Item = k3;
            postKeyKeypad = finalPad;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
            if (key3Item != null) key3Item.SetRevealed(false);
            if (postKeyKeypad != null) postKeyKeypad.SetKeypadEnabled(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(83))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(83, "scroll")) scrollRead = true;
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(83, "box")) { boxSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(83, "book")) { bookSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(83, "statue")) { statueSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void ReadScroll()
        {
            scrollRead = true;
            SaveManager.Instance?.RecordPuzzleSolved(83, "scroll");
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowToast("Scroll Decoded: 'Box 1 Cipher = 725 (Sun-7, Moon-2, Star-5)'!", false, 3.6f);
            RefreshUi();
        }

        public bool OpenFirstBox(int code = 725)
        {
            if (boxSolved) return true;
            if (!scrollRead)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Box 1 Sealed! Decode the Ancient Scroll first.", true, 2.4f);
                return false;
            }
            if (code != 725) return false;
            boxSolved = true;
            SaveManager.Instance?.RecordPuzzleSolved(83, "box");
            if (key1Item != null) key1Item.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Box #1 Opened -> Key #1! Note inside points to Bookshelf Tome #4!", false, 3.8f);
            RefreshUi();
            return true;
        }

        public bool InspectBook4()
        {
            if (bookSolved) return true;
            if (!boxSolved)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Open Box #1 first to know which ancient shelf tome triggers the lock!", true, 2.4f);
                return false;
            }
            bookSolved = true;
            SaveManager.Instance?.RecordPuzzleSolved(83, "book");
            if (key2Item != null) key2Item.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Tome #4 Unlocked -> Key #2! Clue #3: 'Statue Pose: West -> East -> North'!", false, 3.8f);
            RefreshUi();
            return true;
        }

        public bool CycleStatuePose()
        {
            if (statueSolved) return true;
            if (!bookSolved)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Unlock Bookshelf Tome #4 first to reveal the Statue rune pose!", true, 2.4f);
                return false;
            }
            statuePose = (statuePose + 1) % PoseNames.Length;
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (statuePose == 2)
            {
                statueSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(83, "statue");
                if (key3Item != null) key3Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast($"Statue Unveiled Key #3 + Clue #4: Final Vault Combo = {FinalVaultCode}!", false, 4.2f);
            }
            RefreshUi();
            return statueSolved;
        }

        public string GetGraduatedHint(int level)
        {
            if (!scrollRead) return "Read the First Ancient Scroll on the archive desk.";
            if (!boxSolved) return "Open Archive Box #1 using Scroll code 725.";
            if (!bookSolved) return "Inspect Tome #4 on the Stone Bookshelf.";
            if (!statueSolved) return "Cycle the Rotating Stone Statue to 'West -> East -> North'.";
            return $"Insert all 3 Archive Keys into the Stone Vault, then enter final combo {FinalVaultCode}.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"CLUE CHAIN: Scroll({(scrollRead ? "OK" : "..")}) -> Box({(boxSolved ? "OK" : "..")}) -> Tome4({(bookSolved ? "OK" : "..")}) -> Statue({(statueSolved ? "8392!" : PoseNames[statuePose])})";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage83HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(640f, 78f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.11f, 0.06f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.PharaohSand;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
