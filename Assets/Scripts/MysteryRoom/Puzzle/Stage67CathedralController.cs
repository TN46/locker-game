using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage67CathedralController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage67_cathedral";
        public static readonly string[] SunAngles = { "Dawn", "Noon", "Dusk" }; // Target: 1 (Noon)
        public static readonly string[] Symbols = { "Crown", "Cross", "Chalice" }; // Targets: P0=Cross(1), P1=Chalice(2), P2=Crown(0)
        private static readonly int[] TargetPrisms = { 1, 2, 0 };

        [SerializeField] private KeyItem rewardKey;
        private int sunAngle = 0;
        private readonly int[] prisms = { 0, 0, 1 };
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;

        public void ConfigureCathedral(KeyItem keyItem)
        {
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void CycleSunAngle() { if (isSolved) return; sunAngle = (sunAngle + 1) % 3; AudioManager.Instance?.PlaySfx(SfxType.ButtonClick); CheckPrismAlignment(); RefreshUi(); }
        public void CyclePrism(int idx) { if (isSolved || idx < 0 || idx >= 3) return; prisms[idx] = (prisms[idx] + 1) % 3; AudioManager.Instance?.PlaySfx(SfxType.ButtonClick); CheckPrismAlignment(); RefreshUi(); }

        public void SetConfiguration(int sun, int p0, int p1, int p2)
        {
            if (isSolved) return;
            sunAngle = Mathf.Clamp(sun, 0, 2);
            prisms[0] = Mathf.Clamp(p0, 0, 2);
            prisms[1] = Mathf.Clamp(p1, 0, 2);
            prisms[2] = Mathf.Clamp(p2, 0, 2);
            CheckPrismAlignment();
            RefreshUi();
        }

        private void CheckPrismAlignment()
        {
            if (sunAngle != 1) return;
            for (int i = 0; i < 3; i++) if (prisms[i] != TargetPrisms[i]) return;

            isSolved = true;
            if (rewardKey != null) rewardKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Noon Sunbeams Converged on Altar! Cathedral Key Revealed!", false, 3.8f);
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Cathedral Altar Key from the sunlit dais.";
                return "Use the Cathedral Altar Key on the locker keyhole.";
            }
            if (sunAngle != 1)
                return level == 1 ? "Adjust the high window mirror so light pours down vertically." : "Cycle Sun Angle to NOON.";
            for (int i = 0; i < 3; i++)
                if (prisms[i] != TargetPrisms[i])
                    return level == 2 ? $"Check Altar Prayer for Prism #{i + 1}." : $"Set Prism #{i + 1} to {Symbols[TargetPrisms[i]]} (Order: Cross -> Chalice -> Crown).";
            return "Set Sun=Noon and Prisms=Cross, Chalice, Crown.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? "STAINED LIGHT CONVERGED — Collect Cathedral Key!"
                : $"SUN: {SunAngles[sunAngle]} | PRISMS: {Symbols[prisms[0]]} - {Symbols[prisms[1]]} - {Symbols[prisms[2]]}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage67HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.08f, 0.16f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.CathedralViolet;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "Sun", new Vector2(-215f, -34f), new Vector2(132f, 52f), "SUN ANGLE", () => CycleSunAngle());
            MakeBtn(card.transform, "P0", new Vector2(-72f, -34f), new Vector2(132f, 52f), "PRISM 1", () => CyclePrism(0));
            MakeBtn(card.transform, "P1", new Vector2(72f, -34f), new Vector2(132f, 52f), "PRISM 2", () => CyclePrism(1));
            MakeBtn(card.transform, "P2", new Vector2(215f, -34f), new Vector2(132f, 52f), "PRISM 3", () => CyclePrism(2));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.20f, 0.16f, 0.30f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
