using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage80DoubleVaultController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage80_k1";
        public const string Key2Id = "key_stage80_k2";
        public const string CalcPin = "0945"; // Clock 09, 9*3 + Calendar(18) = 45

        [SerializeField] private Transform mazeBall;
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;

        // 4x4 Maze passable cells (1=open, 0=wall): Start (0,0) -> (1,0)->(2,0)->(2,1)->(2,2)->(3,2)->Goal(3,3)
        private static readonly int[,] MazeGrid =
        {
            { 1, 1, 1, 0 },
            { 0, 0, 1, 0 },
            { 0, 0, 1, 1 },
            { 0, 0, 0, 1 }
        };

        private int ballX, ballY;
        private bool calcSolved;
        private bool mazeSolved;
        private TextMeshProUGUI hudTxt;
        private GameObject calcModal;
        private readonly int[] digits = { 0, 0, 0, 0 };
        private TextMeshProUGUI calcPreview;

        public bool CalcSolved => calcSolved;
        public bool MazeSolved => mazeSolved;

        public void ConfigureDoubleVault(Transform ball, KeyItem k1, KeyItem k2)
        {
            mazeBall = ball;
            key1Item = k1;
            key2Item = k2;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(80))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(80, "calc")) { calcSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(80, "maze")) { mazeSolved = true; ballX = 3; ballY = 3; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void OpenCalcModal()
        {
            if (calcModal != null) calcModal.SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
        }

        public void StepDigit(int idx)
        {
            if (calcSolved || idx < 0 || idx >= 4) return;
            digits[idx] = (digits[idx] + 1) % 10;
            AudioManager.Instance?.PlaySfx(SfxType.KeypadBeep);
            if (calcPreview != null) calcPreview.text = $"{digits[0]} {digits[1]} {digits[2]} {digits[3]}";
        }

        public bool SubmitCalcPin(string code = null)
        {
            if (calcSolved) return true;
            string test = code ?? $"{digits[0]}{digits[1]}{digits[2]}{digits[3]}";
            if (test == CalcPin)
            {
                calcSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(80, "calc");
                if (key1Item != null) key1Item.SetRevealed(true);
                if (calcModal != null) calcModal.SetActive(false);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Vault Formula Accepted (0945)! Compartment Revealed Key #1!", false, 3.8f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Wrong Calculation! Clock=09; Formula=(9x3)+Day18=45 -> 0945.", true, 2.8f);
            return false;
        }

        public bool MoveBall(int dx, int dy)
        {
            if (mazeSolved) return true;
            int nx = ballX + dx, ny = ballY + dy;
            if (nx < 0 || nx > 3 || ny < 0 || ny > 3 || MazeGrid[ny, nx] == 0)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Maze Wall Blocked! Check path: East x2 -> North x2 -> East -> North.", true, 2.0f);
                return false;
            }
            ballX = nx; ballY = ny;
            if (mazeBall != null) mazeBall.localPosition = new Vector3(-0.3f + ballX * 0.2f, 0.85f, -0.3f + ballY * 0.2f);
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
            if (ballX == 3 && ballY == 3)
            {
                mazeSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(80, "maze");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Ball Reached Vault Socket! Key #2 Released!", false, 3.8f);
            }
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (!calcSolved)
                return level == 1 ? "Combine Wall Clock (09), Calendar (18), and Calculator formula."
                    : $"Open Calculator Console and submit {CalcPin}.";
            if (!mazeSolved)
                return level == 1 ? "Navigate the Metal Ball from (0,0) to (3,3) inside the glass maze."
                    : "Tap: EAST -> EAST -> NORTH -> NORTH -> EAST -> NORTH.";
            return "Insert both Double Vault Keys into the Master Locker.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"CALC PIN: {(calcSolved ? "Key #1 Ready" : "0945?")} | BALL MAZE: ({ballX},{ballY}) -> Goal (3,3)";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage80HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.12f, 0.15f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.BrassHighlight;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "CalcBtn", new Vector2(-220f, -34f), new Vector2(140f, 52f), "CALCULATOR", OpenCalcModal);
            MakeBtn(card.transform, "NBtn", new Vector2(-80f, -34f), new Vector2(88f, 52f), "NORTH", () => MoveBall(0, 1));
            MakeBtn(card.transform, "SBtn", new Vector2(16f, -34f), new Vector2(88f, 52f), "SOUTH", () => MoveBall(0, -1));
            MakeBtn(card.transform, "WBtn", new Vector2(112f, -34f), new Vector2(88f, 52f), "WEST", () => MoveBall(-1, 0));
            MakeBtn(card.transform, "EBtn", new Vector2(208f, -34f), new Vector2(88f, 52f), "EAST", () => MoveBall(1, 0));

            calcModal = new GameObject("Stage80CalcModal", typeof(RectTransform), typeof(Image));
            calcModal.transform.SetParent(c.transform, false);
            var crt = calcModal.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f); crt.anchorMax = new Vector2(0.5f, 0.5f); crt.sizeDelta = new Vector2(580f, 360f);
            calcModal.GetComponent<Image>().color = new Color(0.11f, 0.12f, 0.16f, 0.96f);
            calcModal.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            var h = new GameObject("H", typeof(RectTransform), typeof(TextMeshProUGUI)); h.transform.SetParent(calcModal.transform, false);
            var hr = h.GetComponent<RectTransform>(); hr.anchorMin = new Vector2(0.05f, 0.68f); hr.anchorMax = new Vector2(0.95f, 0.94f); hr.offsetMin = Vector2.zero; hr.offsetMax = Vector2.zero;
            var ht = h.GetComponent<TextMeshProUGUI>(); ht.text = "CLOCK (09) | FORMULA: (9x3)+18"; ht.fontSize = 21f; ht.fontStyle = FontStyles.Bold; ht.color = Palette.BrassHighlight; ht.alignment = TextAlignmentOptions.Center;

            var pv = new GameObject("PV", typeof(RectTransform), typeof(TextMeshProUGUI)); pv.transform.SetParent(calcModal.transform, false);
            var pvr = pv.GetComponent<RectTransform>(); pvr.anchorMin = new Vector2(0.1f, 0.45f); pvr.anchorMax = new Vector2(0.9f, 0.65f); pvr.offsetMin = Vector2.zero; pvr.offsetMax = Vector2.zero;
            calcPreview = pv.GetComponent<TextMeshProUGUI>(); calcPreview.text = "0 0 0 0"; calcPreview.fontSize = 32f; calcPreview.fontStyle = FontStyles.Bold; calcPreview.color = Color.white; calcPreview.alignment = TextAlignmentOptions.Center;
            for (int d = 0; d < 4; d++)
            {
                int idx = d;
                MakeBtn(calcModal.transform, $"CD{d}", new Vector2(-165f + d * 110f, -38f), new Vector2(94f, 54f), $"D{d + 1}", () => StepDigit(idx));
            }
            MakeBtn(calcModal.transform, "SubCalc", new Vector2(-95f, -124f), new Vector2(175f, 52f), "UNLOCK", () => SubmitCalcPin());
            MakeBtn(calcModal.transform, "ClsCalc", new Vector2(95f, -124f), new Vector2(150f, 52f), "CLOSE", () => calcModal.SetActive(false));
            calcModal.SetActive(false);
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.20f, 0.22f, 0.28f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
