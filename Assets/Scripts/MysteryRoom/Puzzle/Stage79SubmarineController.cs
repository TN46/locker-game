using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage79SubmarineController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage79_k1";
        public const string Key2Id = "key_stage79_k2";
        public const string EmergencyCode = "6524";

        [SerializeField] private Transform[] pipeTransforms = new Transform[4];
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;

        private readonly int[] pipeStates = { 1, 0, 1, 0 }; // Target: { 0, 1, 0, 1 }
        private bool pipeSolved;
        private bool o2Solved;
        private TextMeshProUGUI hudTxt;
        private GameObject o2Modal;
        private readonly int[] digits = { 0, 0, 0, 0 };
        private TextMeshProUGUI codePreview;

        public bool PipeSolved => pipeSolved;
        public bool O2Solved => o2Solved;

        public void ConfigureSubmarine(Transform[] pipes, KeyItem k1, KeyItem k2)
        {
            pipeTransforms = pipes;
            key1Item = k1;
            key2Item = k2;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(79))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(79, "pipes")) { pipeSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(79, "o2")) { o2Solved = true; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void RotatePipe(int idx)
        {
            if (pipeSolved || idx < 0 || idx >= 4) return;
            pipeStates[idx] = (pipeStates[idx] + 1) % 2;
            if (pipeTransforms != null && pipeTransforms[idx] != null)
                pipeTransforms[idx].localRotation = Quaternion.Euler(0f, 0f, pipeStates[idx] * 90f);
            AudioManager.Instance?.PlaySfx(SfxType.ValveTurn);
            if (pipeStates[0] == 0 && pipeStates[1] == 1 && pipeStates[2] == 0 && pipeStates[3] == 1)
            {
                pipeSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(79, "pipes");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.WaterFill);
                UIManager.Instance?.ShowToast("Ballast Pipe Connected! Storage Hatched -> Key #1!", false, 3.8f);
            }
            RefreshUi();
        }

        public void OpenEmergencyPanel()
        {
            if (o2Modal != null) o2Modal.SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
        }

        public void StepDigit(int idx)
        {
            if (o2Solved || idx < 0 || idx >= 4) return;
            digits[idx] = (digits[idx] + 1) % 10;
            AudioManager.Instance?.PlaySfx(SfxType.KeypadBeep);
            if (codePreview != null) codePreview.text = $"{digits[0]} {digits[1]} {digits[2]} {digits[3]}";
        }

        public bool SubmitEmergencyCode(string code = null)
        {
            if (o2Solved) return true;
            string test = code ?? $"{digits[0]}{digits[1]}{digits[2]}{digits[3]}";
            if (test == EmergencyCode)
            {
                o2Solved = true;
                SaveManager.Instance?.RecordPuzzleSolved(79, "o2");
                if (key2Item != null) key2Item.SetRevealed(true);
                if (o2Modal != null) o2Modal.SetActive(false);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Oxygen/Timer Override Accepted (6524)! Key #2 Released!", false, 3.8f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Pressure Mismatch! O2(84-19=65) + Timer(12x2=24).", true, 2.6f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!pipeSolved)
                return level == 1 ? "Rotate the 4 ballast pipes until water flows continuously."
                    : "Flip Pipes 1, 2, 3, and 4 once from start to align (0°, 90°, 0°, 90°).";
            if (!o2Solved)
                return level == 1 ? "Read the Submarine Maintenance Note for O2 (84-19) & Timer (12x2)."
                    : $"Enter {EmergencyCode} in the Emergency O2 Console.";
            return "Insert both submarine keys into the Heavy Steel Vault's circular keyholes.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"PIPES: {(pipeSolved ? "Connected (Key #1)" : $"{pipeStates[0]}-{pipeStates[1]}-{pipeStates[2]}-{pipeStates[3]}")} | O2 CONSOLE: {(o2Solved ? "Key #2 Ready" : "Locked")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage79HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.05f, 0.13f, 0.19f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.CyberNeon;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.CyberNeon; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"P{i}", new Vector2(-215f + i * 105f, -34f), new Vector2(94f, 52f), $"P{i + 1}", () => RotatePipe(idx));
            }
            MakeBtn(card.transform, "O2Btn", new Vector2(205f, -34f), new Vector2(150f, 52f), "O2 CONSOLE", OpenEmergencyPanel);

            o2Modal = new GameObject("Stage79O2Modal", typeof(RectTransform), typeof(Image));
            o2Modal.transform.SetParent(c.transform, false);
            var ort = o2Modal.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0.5f, 0.5f); ort.anchorMax = new Vector2(0.5f, 0.5f); ort.sizeDelta = new Vector2(580f, 360f);
            o2Modal.GetComponent<Image>().color = new Color(0.05f, 0.13f, 0.19f, 0.96f);
            o2Modal.AddComponent<Outline>().effectColor = Palette.CyberNeon;
            var h = new GameObject("H", typeof(RectTransform), typeof(TextMeshProUGUI)); h.transform.SetParent(o2Modal.transform, false);
            var hr = h.GetComponent<RectTransform>(); hr.anchorMin = new Vector2(0.05f, 0.68f); hr.anchorMax = new Vector2(0.95f, 0.94f); hr.offsetMin = Vector2.zero; hr.offsetMax = Vector2.zero;
            var ht = h.GetComponent<TextMeshProUGUI>(); ht.text = "EMERGENCY: O2 (84-19) & DEPTH (12x2)"; ht.fontSize = 20f; ht.fontStyle = FontStyles.Bold; ht.color = Palette.CyberNeon; ht.alignment = TextAlignmentOptions.Center;

            var pv = new GameObject("PV", typeof(RectTransform), typeof(TextMeshProUGUI)); pv.transform.SetParent(o2Modal.transform, false);
            var pvr = pv.GetComponent<RectTransform>(); pvr.anchorMin = new Vector2(0.1f, 0.45f); pvr.anchorMax = new Vector2(0.9f, 0.65f); pvr.offsetMin = Vector2.zero; pvr.offsetMax = Vector2.zero;
            codePreview = pv.GetComponent<TextMeshProUGUI>(); codePreview.text = "0 0 0 0"; codePreview.fontSize = 32f; codePreview.fontStyle = FontStyles.Bold; codePreview.color = Color.white; codePreview.alignment = TextAlignmentOptions.Center;
            for (int d = 0; d < 4; d++)
            {
                int idx = d;
                MakeBtn(o2Modal.transform, $"SD{d}", new Vector2(-165f + d * 110f, -38f), new Vector2(94f, 54f), $"D{d + 1}", () => StepDigit(idx));
            }
            MakeBtn(o2Modal.transform, "SubO2", new Vector2(-95f, -124f), new Vector2(175f, 52f), "UNLOCK", () => SubmitEmergencyCode());
            MakeBtn(o2Modal.transform, "ClsO2", new Vector2(95f, -124f), new Vector2(150f, 52f), "CLOSE", () => o2Modal.SetActive(false));
            o2Modal.SetActive(false);
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.10f, 0.24f, 0.34f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.CyberNeon;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
