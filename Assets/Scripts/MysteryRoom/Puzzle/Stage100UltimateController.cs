using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage100UltimateController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage100_k1";
        public const string Key2Id = "key_stage100_k2";
        public const string Key3Id = "key_stage100_k3";
        public const string Key4Id = "key_stage100_k4";
        public const string FinalMasterCombo = "1947";

        [SerializeField] private KeyItem key1Item, key2Item, key3Item, key4Item;
        [SerializeField] private PasswordLockController masterComboLock;

        private bool searchSolved, chainSolved, targetMirrorSolved, combinedSolved;
        private int chainStep, targetStep;
        private readonly int[] mirrors = { 0, 90 }; // Target 45, 135
        private TextMeshProUGUI hudTxt;

        public bool AllKeysUnlocked => searchSolved && chainSolved && targetMirrorSolved && combinedSolved;

        public void ConfigureUltimate(KeyItem k1, KeyItem k2, KeyItem k3, KeyItem k4, PasswordLockController finalPad)
        {
            key1Item = k1; key2Item = k2; key3Item = k3; key4Item = k4;
            masterComboLock = finalPad;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false); key4Item?.SetRevealed(false);
            if (masterComboLock != null) masterComboLock.SetKeypadEnabled(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(100))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(100, "k1")) { searchSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(100, "k2")) { chainSolved = true; chainStep = 4; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(100, "k3")) { targetMirrorSolved = true; targetStep = 2; mirrors[0] = 45; mirrors[1] = 135; key3Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(100, "k4")) { combinedSolved = true; key4Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool SearchSecretObject(int objIdx) // Index 3 = Hidden Floor Panel
        {
            if (searchSolved) return true;
            if (objIdx == 3)
            {
                searchSolved = true; SaveManager.Instance?.RecordPuzzleSolved(100, "k1");
                key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Secret Floor Panel Lifted -> Origin Master Key #1!", false, 3.8f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowToast("Clue Fragment: Inspect beneath the Hidden Floor Tile near the Detective Desk.", false, 2.5f);
            return false;
        }

        public bool InspectChainClue(int stepIdx)
        {
            if (chainSolved) return true;
            if (stepIdx == chainStep)
            {
                chainStep++; AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (chainStep >= 4)
                {
                    chainSolved = true; SaveManager.Instance?.RecordPuzzleSolved(100, "k2");
                    key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("4-Step Escape Clue Chain Solved -> Master Key #2!", false, 3.8f);
                }
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false;
        }

        public bool ShootFinalTarget(int idx)
        {
            if (targetMirrorSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.Gunshot);
            if (idx == targetStep)
            {
                targetStep++;
                CheckTargetAndLaser();
                RefreshUi(); return true;
            }
            targetStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public void RotateFinalMirror(int idx)
        {
            if (targetMirrorSolved || idx < 0 || idx >= 2) return;
            mirrors[idx] = (mirrors[idx] + 45) % 180; AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            CheckTargetAndLaser();
            RefreshUi();
        }

        private void CheckTargetAndLaser()
        {
            if (targetStep >= 2 && mirrors[0] == 45 && mirrors[1] == 135)
            {
                targetMirrorSolved = true; SaveManager.Instance?.RecordPuzzleSolved(100, "k3");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.LaserHit);
                UIManager.Instance?.ShowToast("Targets Hit + Laser Aligned -> Master Key #3!", false, 3.8f);
            }
        }

        public bool SolveCombinedPuzzle(string code)
        {
            if (combinedSolved) return true;
            if (code == FinalMasterCombo)
            {
                combinedSolved = true; SaveManager.Instance?.RecordPuzzleSolved(100, "k4");
                key4Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Combined Master Code 1947 Verified -> Master Key #4! Insert all 4 keys, then enter 1947 on the Vault!", false, 4.2f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!searchSolved) return "Search the Hidden Floor Panel (#4) near the center-left desk for Key #1.";
            if (!chainSolved) return $"Follow the 4-Step Connected Clue Chain (#1 -> #2 -> #3 -> #4, next #{chainStep + 1}).";
            if (!targetMirrorSolved) return "Shoot Targets #1 & #2 and rotate Mirrors to 45° & 135° for Key #3.";
            if (!combinedSolved) return $"Solve the Combined Master Cipher ({FinalMasterCombo}) for Key #4.";
            return $"Insert all 4 keys into the Central Master Vault, then enter {FinalMasterCombo} when the panel activates!";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"ORIGIN ESCAPE | K1:{(searchSolved ? "OK" : "..")} | K2:{chainStep}/4 | K3:{targetStep}/2+{mirrors[0]}°/{mirrors[1]}° | K4:{(combinedSolved ? "1947!" : "..")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage100HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(650f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.08f, 0.16f, 0.94f); card.AddComponent<Outline>().effectColor = Palette.BrassHighlight;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "C", new Vector2(-200f, -34f), new Vector2(150f, 52f), "CLUE CHAIN", () => InspectChainClue(chainStep));
            MakeBtn(card.transform, "T", new Vector2(-25f, -34f), new Vector2(150f, 52f), "SHOOT TARGET", () => ShootFinalTarget(targetStep));
            MakeBtn(card.transform, "M", new Vector2(165f, -34f), new Vector2(190f, 52f), "COMBINED (1947)", () => SolveCombinedPuzzle(FinalMasterCombo));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.24f, 0.15f, 0.34f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.BrassHighlight; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 14.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
