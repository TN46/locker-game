using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage92CyberController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage92_k1";
        public const string Key2Id = "key_stage92_k2";
        public const string Key3Id = "key_stage92_k3";
        public const string TerminalCode = "4815";

        [SerializeField] private KeyItem key1Item, key2Item, key3Item;
        private readonly int[] nodes = { 0, 0, 1 }; // Target {1, 1, 0}
        private bool termSolved, circuitSolved, camSolved;
        private TextMeshProUGUI hudTxt;

        public bool TermSolved => termSolved;
        public bool CircuitSolved => circuitSolved;
        public bool CamSolved => camSolved;

        public void ConfigureCyber(KeyItem k1, KeyItem k2, KeyItem k3)
        {
            key1Item = k1; key2Item = k2; key3Item = k3;
            key1Item?.SetRevealed(false); key2Item?.SetRevealed(false); key3Item?.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(92))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(92, "term")) { termSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(92, "circ")) { circuitSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(92, "cam")) { camSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud(); RefreshUi();
        }

        public bool SubmitTerminalPassword(string code)
        {
            if (termSolved) return true;
            if (code == TerminalCode)
            {
                termSolved = true; SaveManager.Instance?.RecordPuzzleSolved(92, "term");
                key1Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("Workstation Root Unlocked (4815) -> Key #1!", false, 3.6f);
                RefreshUi(); return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz); return false;
        }

        public void ToggleCircuitNode(int idx)
        {
            if (circuitSolved || idx < 0 || idx >= 3) return;
            nodes[idx] = (nodes[idx] + 1) % 2;
            AudioManager.Instance?.PlaySfx(SfxType.SparkZap);
            if (nodes[0] == 1 && nodes[1] == 1 && nodes[2] == 0)
            {
                circuitSolved = true; SaveManager.Instance?.RecordPuzzleSolved(92, "circ");
                key2Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Cyber Circuit Bridged (1-1-0) -> Key #2!", false, 3.6f);
            }
            RefreshUi();
        }

        public bool ScanCameraFeed(int camIdx)
        {
            if (camSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.SecurityBeep);
            if (camIdx == 2)
            {
                camSolved = true; SaveManager.Instance?.RecordPuzzleSolved(92, "cam");
                key3Item?.SetRevealed(true); AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("CCTV #3 Override Code (772) Verified -> Key #3!", false, 3.6f);
                RefreshUi(); return true;
            }
            UIManager.Instance?.ShowToast($"Feed #{camIdx + 1}: Password Fragment = {(camIdx == 0 ? "48__" : "__15")}. Check Feed #3!", false, 2.5f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!termSolved) return $"Combine CCTV #1 & #2 notes and submit {TerminalCode} on Workstation.";
            if (!circuitSolved) return "Toggle Circuit Nodes 1, 2, 3 once each to set 1-1-0.";
            if (!camSolved) return "Scan Security Camera Feed #3.";
            return "Insert all 3 Cyber Keys into the Electronic Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"TERM(4815):{(termSolved ? "OK" : "..")} | CIRCUIT:{nodes[0]}-{nodes[1]}-{nodes[2]} | CCTV#3:{(camSolved ? "OK" : "Scan")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>(); Transform hud = c != null ? c.transform.Find("HUDPanel") : null; if (hud == null) return;
            var card = new GameObject("Stage92HudCard", typeof(RectTransform), typeof(Image)); card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>(); rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f); rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.04f, 0.08f, 0.14f, 0.92f); card.AddComponent<Outline>().effectColor = Palette.CyberNeon;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.CyberNeon; hudTxt.alignment = TextAlignmentOptions.Center;
            MakeBtn(card.transform, "TermBtn", new Vector2(-210f, -34f), new Vector2(150f, 52f), "LOGIN (4815)", () => SubmitTerminalPassword(TerminalCode));
            for (int i = 0; i < 3; i++) { int n = i; MakeBtn(card.transform, $"N{i}", new Vector2(-35f + i * 115f, -34f), new Vector2(104f, 52f), $"NODE {i + 1}", () => ToggleCircuitNode(n)); }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button)); g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.08f, 0.20f, 0.30f, 0.96f); g.AddComponent<Outline>().effectColor = Palette.CyberNeon; g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
