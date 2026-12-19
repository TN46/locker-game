using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage98AlchemistController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage98_k1";
        public const string Key2Id = "key_stage98_k2";
        public const string Key3Id = "key_stage98_k3";
        public const string Key4Id = "key_stage98_k4";
        private static readonly int[] Weights = { 12, 18, 24, 30 };

        [SerializeField] private KeyItem key1Item, key2Item, key3Item, key4Item;
        private int wtIdx, mixStep, runeStep;
        private readonly int[] rings = { 0, 0, 0, 0 }; // Target {1, 1, 1, 1}
        private bool scaleSolved, mixSolved, runeSolved, ringSolved;
        private TextMeshProUGUI hudTxt;

        public bool AllSolved => scaleSolved && mixSolved && runeSolved && ringSolved;

        public void ConfigureAlchemist98(KeyItem k1, KeyItem k2, KeyItem k3, KeyItem k4)
        {
            key1Item = k1; key2Item = k2; key3Item = k3; key4Item = k4;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false); key4Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(98))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(98, "scale")) { scaleSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(98, "mix")) { mixSolved = true; mixStep = 4; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(98, "rune")) { runeSolved = true; runeStep = 3; key3Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(98, "ring")) { ringSolved = true; key4Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool StepScale(int? explicitG = null)
        {
            if (scaleSolved) return true;
            if (!explicitG.HasValue) wtIdx = (wtIdx + 1) % Weights.Length;
            int g = explicitG ?? Weights[wtIdx];
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (g == 24)
            {
                scaleSolved = true; SaveManager.Instance?.RecordPuzzleSolved(98, "scale");
                key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Elixir Scale Balanced (24g) -> Key #1!", false, 3.6f);
            }
            RefreshUi(); return scaleSolved;
        }

        public bool PourLiquid(int bottleIdx)
        {
            if (mixSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.WaterFlow);
            if (bottleIdx == mixStep)
            {
                mixStep++;
                if (mixStep >= 4)
                {
                    mixSolved = true; SaveManager.Instance?.RecordPuzzleSolved(98, "mix");
                    key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("4 Potions Transmuted -> Key #2!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            mixStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public bool TapRune(int idx)
        {
            if (runeSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.MagicChime);
            if (idx == runeStep)
            {
                runeStep++;
                if (runeStep >= 3)
                {
                    runeSolved = true; SaveManager.Instance?.RecordPuzzleSolved(98, "rune");
                    key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Alchemical Wall Runes Decoded -> Key #3!", false, 3.6f);
                }
                RefreshUi(); return true;
            }
            runeStep = 0; AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); RefreshUi(); return false;
        }

        public void RotateRing(int idx)
        {
            if (ringSolved || idx < 0 || idx >= 4) return;
            rings[idx] = (rings[idx] + 1) % 2;
            AudioManager.Instance?.PlaySfx(SfxType.StoneGrind);
            if (rings[0] == 1 && rings[1] == 1 && rings[2] == 1 && rings[3] == 1)
            {
                ringSolved = true; SaveManager.Instance?.RecordPuzzleSolved(98, "ring");
                key4Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("4 Rotating Alchemy Rings Aligned -> Key #4!", false, 3.6f);
            }
            RefreshUi();
        }

        public string GetGraduatedHint(int level)
        {
            if (!scaleSolved) return "Adjust the Mechanical Scale to 24g.";
            if (!mixSolved) return $"Pour Bottles #1 -> #2 -> #3 -> #4 (next: #{mixStep + 1}).";
            if (!runeSolved) return $"Activate Wall Runes #1 -> #2 -> #3 (next: #{runeStep + 1}).";
            if (!ringSolved) return "Rotate all 4 Alchemy Rings once each to lock alignment (1-1-1-1).";
            return "Insert all 4 Alchemist Keys into the Magical Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"SCALE:{(scaleSolved ? "24g OK" : Weights[wtIdx] + "g")} | MIX:{mixStep}/4 | RUNES:{runeStep}/3 | RINGS:{rings[0]}{rings[1]}{rings[2]}{rings[3]}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage98HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.14f, 0.12f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.LabEmerald;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "Scl", new Vector2(-225f, -34f), new Vector2(115f, 52f), "SCALE +", () => StepScale());
            for (int i = 0; i < 4; i++) { int r = i; MakeBtn(card.transform, $"R{i}", new Vector2(-95f + i * 105f, -34f), new Vector2(94f, 52f), $"RING {i + 1}", () => RotateRing(r)); }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.12f, 0.28f, 0.22f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.LabEmerald; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 14.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
