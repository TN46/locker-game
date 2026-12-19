using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage77RailwayController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage77_k1";
        public const string Key2Id = "key_stage77_k2";
        public static readonly string[] SignalColors = { "RED", "AMBER", "GREEN" };
        // Targets: Switch 0=GREEN(2), Switch 1=AMBER(1), Switch 2=GREEN(2), Switch 3=RED(0)
        private static readonly int[] TargetSignals = { 2, 1, 2, 0 };

        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;

        private readonly int[] signals = { 0, 0, 0, 2 };
        private bool signalSolved;
        private bool trainSolved;
        private TextMeshProUGUI hudTxt;

        public bool SignalSolved => signalSolved;
        public bool TrainSolved => trainSolved;

        public void ConfigureRailway(KeyItem k1, KeyItem k2)
        {
            key1Item = k1;
            key2Item = k2;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(77))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(77, "signal")) { signalSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(77, "train")) { trainSolved = true; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public void CycleSignal(int idx)
        {
            if (signalSolved || idx < 0 || idx >= 4) return;
            signals[idx] = (signals[idx] + 1) % 3;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            CheckSignals();
            RefreshUi();
        }

        public void SetSignals(int s0, int s1, int s2, int s3)
        {
            if (signalSolved) return;
            signals[0] = s0; signals[1] = s1; signals[2] = s2; signals[3] = s3;
            CheckSignals();
            RefreshUi();
        }

        private void CheckSignals()
        {
            for (int i = 0; i < 4; i++) if (signals[i] != TargetSignals[i]) return;
            signalSolved = true;
            SaveManager.Instance?.RecordPuzzleSolved(77, "signal");
            if (key1Item != null) key1Item.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Railway Signals Aligned (GREEN-AMBER-GREEN-RED)! Key #1 Revealed!", false, 3.8f);
        }

        public bool SelectTrainCar(int carNumber)
        {
            if (trainSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (carNumber == 30)
            {
                trainSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(77, "train");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Express Car #30 Unlocked! Key #2 Inside!", false, 3.6f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast($"Car #{carNumber}: Wrong pattern! Timetable: 2, 6, 12, 20, ?, 42.", true, 2.5f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!signalSolved)
            {
                if (level == 1) return "Read the Signal Chart beside the Railway Timetable.";
                return "Set Signal Levers to: 1=GREEN, 2=AMBER, 3=GREEN, 4=RED.";
            }
            if (!trainSolved)
            {
                if (level == 1) return "Calculate the missing number in Timetable sequence: 2, 6, 12, 20, ?, 42 (+4, +6, +8, +10...).";
                return "Select Express Train Carriage #30.";
            }
            return "Insert both railway keys into the Industrial Station Locker.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"SIGNALS: {SignalColors[signals[0]]}/{SignalColors[signals[1]]}/{SignalColors[signals[2]]}/{SignalColors[signals[3]]} | TRAIN #30: {(trainSolved ? "Opened" : "Locked")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage77HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.08f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.RailwayRust;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"Sig{i}", new Vector2(-195f + i * 130f, -34f), new Vector2(118f, 52f), $"SIG {i + 1}", () => CycleSignal(idx));
            }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.26f, 0.17f, 0.12f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
