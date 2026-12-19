using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage63AlchemyController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage63_alch";
        // Targets: Scale A=12g (3+9), Scale B=15g (5+10), Scale C=9g (2+7)
        private static readonly int[][] ScaleOptions =
        {
            new[] { 6, 9, 12, 14 },
            new[] { 10, 12, 15, 18 },
            new[] { 5, 7, 9, 11 }
        };
        private static readonly int[] TargetIdx = { 2, 2, 2 }; // 12g, 15g, 9g

        [SerializeField] private KeyItem rewardKey;
        private readonly int[] currentOpt = { 0, 0, 0 };
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;

        public void ConfigureAlchemy(KeyItem keyItem)
        {
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void CycleScaleWeight(int idx)
        {
            if (isSolved || idx < 0 || idx >= 3) return;
            currentOpt[idx] = (currentOpt[idx] + 1) % ScaleOptions[idx].Length;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            CheckAllBalanced();
            RefreshUi();
        }

        public void SetScaleOption(int scaleIdx, int optIdx)
        {
            if (isSolved || scaleIdx < 0 || scaleIdx >= 3) return;
            currentOpt[scaleIdx] = Mathf.Clamp(optIdx, 0, ScaleOptions[scaleIdx].Length - 1);
            CheckAllBalanced();
            RefreshUi();
        }

        private void CheckAllBalanced()
        {
            for (int i = 0; i < 3; i++)
                if (currentOpt[i] != TargetIdx[i]) return;

            isSolved = true;
            if (rewardKey != null) rewardKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("All 3 Alchemist Scales Balanced! Philosopher's Key Created!", false, 3.8f);
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Transmuted Golden Key from the Alchemy Crucible.";
                return "Use the Transmuted Golden Key on the locker keyhole.";
            }
            if (level == 1) return "Read the Alchemy Formula Ledger to compute the target grams for Scales A, B, and C.";
            for (int i = 0; i < 3; i++)
                if (currentOpt[i] != TargetIdx[i])
                    return level == 2
                        ? $"Check Scale {(char)('A' + i)}: combine the elixir vial weights from the notes."
                        : $"Adjust Scale {(char)('A' + i)} to {ScaleOptions[i][TargetIdx[i]]}g (Targets: A=12g, B=15g, C=9g).";
            return "Set A=12g, B=15g, C=9g.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? "EQUILIBRIUM TRANSMUTED — Collect Alchemist Key!"
                : $"SCALES: A={ScaleOptions[0][currentOpt[0]]}g | B={ScaleOptions[1][currentOpt[1]]}g | C={ScaleOptions[2][currentOpt[2]]}g";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage63HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.08f, 0.14f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"S{i}", new Vector2(-175f + i * 175f, -34f), new Vector2(158f, 52f), $"SCALE {(char)('A' + i)}", () => CycleScaleWeight(idx));
            }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.20f, 0.18f, 0.28f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
