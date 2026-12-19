using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage95CloneController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage95_k1";
        public const string Key2Id = "key_stage95_k2";
        public const string Key3Id = "key_stage95_k3";
        public const string Key4Id = "key_stage95_k4";
        private static readonly int[] SwitchOrder = { 0, 2, 1 };

        [SerializeField] private KeyItem key1Item, key2Item, key3Item, key4Item;

        private int shadowStep; // 0(Left)->1(Up)->2(Right)
        private bool shadowSolved;
        private int switchStep;
        private bool cloneSolved;
        private readonly int[] podPos = { 0, 1 }; // Target: both 2!
        private bool syncSolved, storageSolved;
        private TextMeshProUGUI hudTxt;

        public bool AllSolved => shadowSolved && cloneSolved && syncSolved && storageSolved;

        public void ConfigureCloneLab(KeyItem k1, KeyItem k2, KeyItem k3, KeyItem k4)
        {
            key1Item = k1; key2Item = k2; key3Item = k3; key4Item = k4;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false); key4Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(95))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(95, "shadow")) { shadowSolved = true; shadowStep = 3; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(95, "clone")) { cloneSolved = true; switchStep = 3; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(95, "sync")) { syncSolved = true; podPos[0] = 2; podPos[1] = 2; key3Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(95, "stor")) { storageSolved = true; key4Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool CopyShadowMove(int moveIdx)
        {
            if (shadowSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
            if (moveIdx == shadowStep)
            {
                shadowStep++;
                if (shadowStep >= 3)
                {
                    shadowSolved = true; SaveManager.Instance?.RecordPuzzleSolved(95, "shadow");
                    key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Shadow Silhouette Mirrored (Left-Up-Right) -> Key #1!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            shadowStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public bool ToggleCloneSwitch(int swIdx)
        {
            if (cloneSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.SparkZap);
            if (swIdx == SwitchOrder[switchStep])
            {
                switchStep++;
                if (switchStep >= 3)
                {
                    cloneSolved = true; SaveManager.Instance?.RecordPuzzleSolved(95, "clone");
                    key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    UIManager.Instance?.ShowToast("Cloning Chamber Online (1-3-2) -> Key #2!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            switchStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public void StepSyncPod(int podIdx)
        {
            if (syncSolved || podIdx < 0 || podIdx >= 2) return;
            podPos[podIdx] = (podPos[podIdx] + 1) % 3;
            AudioManager.Instance?.PlaySfx(SfxType.HologramLock);
            if (podPos[0] == 2 && podPos[1] == 2)
            {
                syncSolved = true; SaveManager.Instance?.RecordPuzzleSolved(95, "sync");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Dual Cloning Pods Synchronized (2/2) -> Key #3!", false, 3.6f);
            }
            RefreshUi();
        }

        public bool SearchStoragePod(int storIdx)
        {
            if (storageSolved) return true;
            if (storIdx == 2)
            {
                storageSolved = true; SaveManager.Instance?.RecordPuzzleSolved(95, "stor");
                key4Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Cryo Storage #3 Opened -> Key #4!", false, 3.6f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.Inspect); return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!shadowSolved) return "Mirror the Shadow Wall moves: Left -> Up -> Right.";
            if (!cloneSolved) return "Trigger Clone Breakers in order: #1 -> #3 -> #2.";
            if (!syncSolved) return "Step Sync Pod #1 & #2 until both align at target level 2.";
            if (!storageSolved) return "Inspect Cryo Container #3 in the side lab.";
            return "Insert all 4 Clone Keys into the Electronic Cloning Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"SHADOW:{shadowStep}/3 | CHAMBER:{switchStep}/3 | SYNC:{podPos[0]}&{podPos[1]}(2) | CRYO#3:{(storageSolved ? "OK" : "..")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage95HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.06f, 0.16f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.CyberNeon;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.CyberNeon; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "Shd", new Vector2(-215f, -34f), new Vector2(140f, 52f), "SHADOW MOVE", () => CopyShadowMove(shadowStep));
            MakeBtn(card.transform, "Sw", new Vector2(-70f, -34f), new Vector2(135f, 52f), "CLONE SW", () => ToggleCloneSwitch(SwitchOrder[switchStep % 3]));
            MakeBtn(card.transform, "P0", new Vector2(75f, -34f), new Vector2(125f, 52f), "SYNC POD 1", () => StepSyncPod(0));
            MakeBtn(card.transform, "P1", new Vector2(210f, -34f), new Vector2(125f, 52f), "SYNC POD 2", () => StepSyncPod(1));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.14f, 0.12f, 0.30f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.CyberNeon; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 14.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
