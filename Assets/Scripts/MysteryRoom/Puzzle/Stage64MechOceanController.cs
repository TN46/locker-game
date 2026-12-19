using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage64MechOceanController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage64_mech";
        // Targets: Chamber A=100% (idx 2), Chamber B=50% (idx 1), Chamber C=100% (idx 2)
        private static readonly int[] TargetIdx = { 2, 1, 2 };
        private static readonly int[] PctValues = { 0, 50, 100 };

        [SerializeField] private Transform floatingCapsule;
        [SerializeField] private KeyItem rewardKey;

        private readonly int[] levels = { 0, 0, 0 };
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;

        public void ConfigureOcean(Transform capsule, KeyItem keyItem)
        {
            floatingCapsule = capsule;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void CycleChamberLevel(int idx)
        {
            if (isSolved || idx < 0 || idx >= 3) return;
            levels[idx] = (levels[idx] + 1) % 3;
            AudioManager.Instance?.PlaySfx(SfxType.ValveTurn);
            CheckChambers();
            RefreshUi();
        }

        public void SetChamberLevel(int idx, int lvlIdx)
        {
            if (isSolved || idx < 0 || idx >= 3) return;
            levels[idx] = Mathf.Clamp(lvlIdx, 0, 2);
            CheckChambers();
            RefreshUi();
        }

        private void CheckChambers()
        {
            for (int i = 0; i < 3; i++)
                if (levels[i] != TargetIdx[i]) return;

            isSolved = true;
            if (floatingCapsule != null) floatingCapsule.localPosition += new Vector3(0f, 0.9f, 0f);
            if (rewardKey != null) rewardKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.WaterFill);
            UIManager.Instance?.ShowToast("Fluid Buoyancy Restored! Capsule Floated Up with the Mechanical Ocean Key!", false, 4.0f);
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Mechanical Ocean Key atop Chamber C.";
                return "Insert the Mechanical Ocean Key into the locker keyhole.";
            }
            if (level == 1) return "Inspect the Hydraulic Schematic on the deck for the required water percentages in Chambers A, B, and C.";
            for (int i = 0; i < 3; i++)
                if (levels[i] != TargetIdx[i])
                    return $"Set Chamber {(char)('A' + i)} to {PctValues[TargetIdx[i]]}% (Targets: A=100%, B=50%, C=100%).";
            return "Set A=100%, B=50%, C=100%.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? "CAPSULE SURFACED — Collect Mechanical Key!"
                : $"CHAMBERS: A={PctValues[levels[0]]}% | B={PctValues[levels[1]]}% | C={PctValues[levels[2]]}%";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage64HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.14f, 0.16f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.OceanTeal;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"G{i}", new Vector2(-175f + i * 175f, -34f), new Vector2(158f, 52f), $"GATE {(char)('A' + i)}", () => CycleChamberLevel(idx));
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
