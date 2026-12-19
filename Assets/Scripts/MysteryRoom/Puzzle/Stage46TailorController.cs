using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage46TailorController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string SafeCode = "6294";
        public static readonly string[] ThreadNames = { "Crimson Red", "Royal Gold", "Cobalt Blue" };
        public static readonly string[] DirNames = { "Horizontal", "Diagonal", "Vertical" };
        // Slot 0: Red(0) + Horizontal(0); Slot 1: Gold(1) + Diagonal(1); Slot 2: Blue(2) + Vertical(2)
        private static readonly int[] TargetThreads = { 0, 1, 2 };
        private static readonly int[] TargetDirs = { 0, 1, 2 };

        [SerializeField] private PasswordLockController passwordLock;
        [SerializeField] private Renderer[] stitchRenderers = new Renderer[3];

        private int selectedThread = -1;
        private readonly int[] placedThreads = { -1, -1, -1 };
        private readonly int[] placedDirs = { 0, 0, 0 };
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;
        public int SelectedThread => selectedThread;

        public void ConfigureTailor(PasswordLockController lockCtrl, Renderer[] renderers)
        {
            passwordLock = lockCtrl;
            stitchRenderers = renderers;
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void SelectThread(int threadIdx)
        {
            if (isSolved || threadIdx < 0 || threadIdx >= 3) return;
            selectedThread = threadIdx;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            UIManager.Instance?.ShowToast($"Thread Selected: {ThreadNames[threadIdx]}", false, 1.8f);
            RefreshUi();
        }

        public bool ApplyStitch(int slotIdx, int threadIdx, int dirIdx)
        {
            if (isSolved || slotIdx < 0 || slotIdx >= 3) return true;
            selectedThread = Mathf.Clamp(threadIdx, 0, 2);
            placedThreads[slotIdx] = selectedThread;
            placedDirs[slotIdx] = Mathf.Clamp(dirIdx, 0, 2);
            UpdateStitchVisual(slotIdx);
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            CheckPattern();
            return isSolved;
        }

        public void CycleStitchSlot(int slotIdx)
        {
            if (isSolved || slotIdx < 0 || slotIdx >= 3) return;
            if (selectedThread < 0)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Pick a colored thread spool on the table or HUD first!", true, 2.2f);
                return;
            }
            if (placedThreads[slotIdx] == selectedThread)
                placedDirs[slotIdx] = (placedDirs[slotIdx] + 1) % 3;
            else
                placedThreads[slotIdx] = selectedThread;

            UpdateStitchVisual(slotIdx);
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            UIManager.Instance?.ShowToast($"Slot {slotIdx + 1}: {ThreadNames[placedThreads[slotIdx]]} ({DirNames[placedDirs[slotIdx]]})", false, 2.0f);
            CheckPattern();
        }

        private void UpdateStitchVisual(int slotIdx)
        {
            if (stitchRenderers == null || slotIdx >= stitchRenderers.Length || stitchRenderers[slotIdx] == null) return;
            Color c = placedThreads[slotIdx] switch
            {
                0 => new Color(0.82f, 0.18f, 0.20f),
                1 => Palette.BrassHighlight,
                _ => new Color(0.20f, 0.45f, 0.88f)
            };
            Material m = Application.isPlaying ? stitchRenderers[slotIdx].material : stitchRenderers[slotIdx].sharedMaterial;
            m.color = c;
            stitchRenderers[slotIdx].transform.localRotation = Quaternion.Euler(0f, 0f, placedDirs[slotIdx] * 45f);
        }

        private void CheckPattern()
        {
            for (int i = 0; i < 3; i++)
                if (placedThreads[i] != TargetThreads[i] || placedDirs[i] != TargetDirs[i]) { RefreshUi(); return; }

            isSolved = true;
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast($"Embroidery Pattern Matched! Revealed Code: {SafeCode}", false, 4.2f);
            RefreshUi();
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return $"Your clue: Enter {SafeCode} on the tailor locker keypad.";
            if (level == 1) return "Read the tailor pattern sheet on the bench: three colored threads each need a unique stitch angle.";
            for (int i = 0; i < 3; i++)
            {
                if (placedThreads[i] != TargetThreads[i] || placedDirs[i] != TargetDirs[i])
                {
                    if (level == 2) return $"Check Stitch Slot #{i + 1}: inspect the ledger swatch for its thread and angle.";
                    return $"Set Slot #{i + 1} to {ThreadNames[TargetThreads[i]]} + {DirNames[TargetDirs[i]]}.";
                }
            }
            return $"Enter {SafeCode}.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            string s = isSolved
                ? $"EMBROIDERY COMPLETE — CODE: {SafeCode}"
                : $"LOOM STITCHING | Thread: {(selectedThread >= 0 ? ThreadNames[selectedThread] : "None")}\n" +
                  $"S1:{Fmt(0)} | S2:{Fmt(1)} | S3:{Fmt(2)}";
            hudTxt.text = s;
        }

        private string Fmt(int i) => placedThreads[i] < 0 ? "--" : $"{ThreadNames[placedThreads[i]].Split(' ')[1]}/{DirNames[placedDirs[i]].Substring(0, 1)}";

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage46HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(560f, 134f);
            card.GetComponent<Image>().color = new Color(0.10f, 0.08f, 0.13f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.45f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"Th_{i}", new Vector2(-170f + i * 170f, -34f), new Vector2(154f, 52f), ThreadNames[i].Split(' ')[1].ToUpper(), () => SelectThread(idx));
            }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.18f, 0.24f, 0.34f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
