using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage54AquariumController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] FoodIds = { "item_stage54_food0", "item_stage54_food1", "item_stage54_food2" };
        public static readonly string[] FoodNames = { "Kelp Seaweed", "Marine Pellets", "Brine Shrimp" };
        public const string KeyId = "key_stage54_aqua";
        // Valve states: 0=CLOSED, 1=OPEN, 2=DIVERT -> Target: { 1 (OPEN), 1 (OPEN), 2 (DIVERT) }
        private static readonly int[] TargetValves = { 1, 1, 2 };
        private static readonly string[] ValveNames = { "CLOSED", "OPEN", "DIVERT" };

        [SerializeField] private KeyItem rewardKey;

        private readonly bool[] fed = new bool[3];
        private readonly int[] valves = { 0, 0, 0 };
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;

        public void ConfigureAquarium(KeyItem keyItem)
        {
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool FeedTank(int tankIdx)
        {
            if (isSolved || tankIdx < 0 || tankIdx >= 3 || fed[tankIdx]) return true;
            string reqId = FoodIds[tankIdx];
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(reqId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect the fish food containers on the counter first!", true, 2.4f);
                return false;
            }
            if (InventoryManager.Instance.SelectedKeyId != reqId)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast($"Wrong Fish Diet! Select '{FoodNames[tankIdx]}' for Tank #{tankIdx + 1}!", true, 2.6f);
                return false;
            }

            InventoryManager.Instance.MarkKeyUsed(reqId);
            fed[tankIdx] = true;
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            UIManager.Instance?.ShowToast($"Tank #{tankIdx + 1} Fed Properly!", false, 2.2f);
            CheckComplete();
            RefreshUi();
            return true;
        }

        public void CycleValve(int idx)
        {
            if (isSolved || idx < 0 || idx >= 3) return;
            valves[idx] = (valves[idx] + 1) % 3;
            AudioManager.Instance?.PlaySfx(SfxType.ValveTurn);
            CheckComplete();
            RefreshUi();
        }

        private void CheckComplete()
        {
            if (isSolved) return;
            for (int i = 0; i < 3; i++)
                if (!fed[i] || valves[i] != TargetValves[i]) return;

            isSolved = true;
            if (rewardKey != null) rewardKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.WaterFill);
            UIManager.Instance?.ShowToast("All Fish Fed & Channels Routed! Dolphin retrieved the Pearl Key!", false, 4.0f);
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Pearl Key from the Aquarium Delivery Basin.";
                return "Insert the Pearl Key into the locker keyhole.";
            }
            for (int i = 0; i < 3; i++)
            {
                if (!fed[i])
                {
                    if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(FoodIds[i]))
                        return $"Collect '{FoodNames[i]}' from the Aquarium supply bench.";
                    return level == 1
                        ? "Read the Keeper's Diet Chart to match each tank's fish with the right food."
                        : $"Select '{FoodNames[i]}' in your Inventory and feed Tank #{i + 1}.";
                }
            }
            if (level == 1) return "Check the Flow Schematic for the 3 tank valve settings.";
            return "Set Valves to: Tank 1 = OPEN, Tank 2 = OPEN, Tank 3 = DIVERT.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            int fCnt = (fed[0] ? 1 : 0) + (fed[1] ? 1 : 0) + (fed[2] ? 1 : 0);
            hudTxt.text = isSolved
                ? "AQUARIUM SOLVED — Collect Key at Basin!"
                : $"FED: {fCnt}/3 | VALVES: [{ValveNames[valves[0]]} / {ValveNames[valves[1]]} / {ValveNames[valves[2]]}]";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage54HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.14f, 0.18f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.OceanTeal;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"V{i}", new Vector2(-175f + i * 175f, -34f), new Vector2(158f, 52f), $"VALVE {i + 1}", () => CycleValve(idx));
            }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.12f, 0.25f, 0.34f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
