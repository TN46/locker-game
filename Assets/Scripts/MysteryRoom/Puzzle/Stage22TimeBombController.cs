using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage22TimeBombController : InteractiveObject
    {
        public static readonly string[] RequiredOrder = { "Blue", "Yellow", "Green", "Red" };

        [SerializeField] private float totalSeconds = 180f;
        [SerializeField] private float wrongPenaltySeconds = 25f;
        [SerializeField] private Transform compartmentDoor;
        [SerializeField] private KeyItem defuseKey;
        [SerializeField] private Renderer bombLedRenderer;

        private float remainingSeconds;
        private int cutStep;
        private bool isDefused;
        private readonly HashSet<string> cutWires = new HashSet<string>();
        private Stage22BombWireButton[] wireButtons;
        private TextMeshProUGUI timerHudText;
        private GameObject bombModal;
        private TextMeshProUGUI modalTimerText;
        private TextMeshProUGUI modalStatusText;

        public float RemainingSeconds => remainingSeconds;
        public int CutStep => cutStep;
        public bool IsDefused => isDefused;
        public override string ActionLabel => isDefused ? "Bomb Defused" : "Inspect Time Bomb";

        public bool IsWireCut(string color) => cutWires.Contains(color);

        public void ConfigureBomb(Transform door, KeyItem keyItem, Renderer led, Stage22BombWireButton[] wires = null)
        {
            compartmentDoor = door; defuseKey = keyItem; bombLedRenderer = led; wireButtons = wires;
            objectName = "Countdown Time Bomb"; canInspect = false; maxInteractDistance = 3.8f;
            if (defuseKey != null) defuseKey.SetRevealed(false);
            remainingSeconds = totalSeconds;
        }

        private void Start()
        {
            remainingSeconds = totalSeconds;
            EnsureTimerHud();
        }

        private void Update()
        {
            if (isDefused) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused) return;

            remainingSeconds -= Time.deltaTime;
            if (remainingSeconds <= 0f)
            {
                TriggerExplosionReset();
                return;
            }
            UpdateTimerReadouts();
        }

        public bool CutWire(string color, out string feedback)
        {
            if (isDefused) { feedback = "Bomb already defused!"; return true; }
            if (cutWires.Contains(color))
            {
                feedback = $"{color} wire already cut! Next: {RequiredOrder[Mathf.Clamp(cutStep, 0, RequiredOrder.Length - 1)]}";
                if (modalStatusText != null) modalStatusText.text = feedback;
                UIManager.Instance?.ShowToast(feedback, false, 1.8f);
                return true;
            }

            if (RequiredOrder[cutStep] == color)
            {
                cutWires.Add(color);
                cutStep++;
                if (wireButtons != null)
                {
                    for (int i = 0; i < wireButtons.Length; i++)
                    {
                        if (wireButtons[i] != null && wireButtons[i].WireColor == color && !wireButtons[i].IsAlreadyCut)
                            wireButtons[i].MarkCutVisual();
                    }
                }
                AudioManager.Instance?.PlaySfx(SfxType.WireConnect);
                if (cutStep >= RequiredOrder.Length)
                {
                    isDefused = true;
                    feedback = "BOMB DEFUSED! Compartment unlocked!";
                    CloseModal();
                    StartCoroutine(DefuseSuccessRoutine());
                    return true;
                }
                feedback = $"Cut {color}! ({cutStep}/{RequiredOrder.Length})";
                if (modalStatusText != null) modalStatusText.text = feedback;
                UIManager.Instance?.ShowToast(feedback, false, 1.8f);
                return true;
            }

            remainingSeconds = Mathf.Max(1f, remainingSeconds - wrongPenaltySeconds);
            AudioManager.Instance?.PlaySfx(SfxType.AlarmSiren);
            feedback = $"Wrong Wire! -{Mathf.RoundToInt(wrongPenaltySeconds)}s Penalty!";
            if (modalStatusText != null) modalStatusText.text = feedback;
            UIManager.Instance?.ShowToast(feedback, true, 2.2f);
            UpdateTimerReadouts();
            return false;
        }

        public void ForceTimeoutForTest()
        {
            remainingSeconds = 0f;
            TriggerExplosionReset();
        }

        private void TriggerExplosionReset()
        {
            AudioManager.Instance?.PlaySfx(SfxType.ExplosionBoom);
            cutStep = 0;
            remainingSeconds = totalSeconds;
            UIManager.Instance?.ShowToast("BOOM! Time ran out — Bomb Timer Reset!", true, 3.0f);
            UpdateTimerReadouts();
        }

        private IEnumerator DefuseSuccessRoutine()
        {
            StageObjectiveHUD.Instance?.SetStepCompleted(0);
            StageObjectiveHUD.Instance?.SetStepCompleted(1);
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            if (bombLedRenderer != null)
            {
                Material m = Application.isPlaying ? bombLedRenderer.material : bombLedRenderer.sharedMaterial;
                m.color = Palette.EmeraldSuccess;
            }
            UIManager.Instance?.ShowToast("BOMB DEFUSED! Secret compartment opened!", false, 3.2f);
            if (compartmentDoor != null)
            {
                Vector3 src = compartmentDoor.localPosition; Vector3 dst = src + new Vector3(0f, 0f, 0.34f);
                float t = 0f;
                while (t < 0.65f) { t += Time.deltaTime; compartmentDoor.localPosition = Vector3.Lerp(src, dst, t / 0.65f); yield return null; }
            }
            if (defuseKey != null) defuseKey.SetRevealed(true);
            UpdateTimerReadouts();
        }

        private void UpdateTimerReadouts()
        {
            int mins = Mathf.FloorToInt(remainingSeconds / 60f);
            int secs = Mathf.FloorToInt(remainingSeconds % 60f);
            string formatted = isDefused ? "DEFUSED" : $"{mins:00}:{secs:00}";
            Color col = isDefused ? Palette.EmeraldSuccess : (remainingSeconds < 45f ? Palette.DangerRed : Palette.BrassHighlight);
            if (timerHudText != null) { timerHudText.text = $"TIMER: {formatted}"; timerHudText.color = col; }
            if (modalTimerText != null) { modalTimerText.text = formatted; modalTimerText.color = col; }
        }

        public string GetNextBombHint()
        {
            if (isDefused)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey("key_stage22_bomb"))
                    return "Collect the Golden Key inside the opened compartment.";
                return "Use the Golden Key on the locker keyhole.";
            }
            return $"Cut the {RequiredOrder[Mathf.Clamp(cutStep, 0, RequiredOrder.Length - 1)]} wire next! (Sequence from lab docs)";
        }

        public override void Interact(InteractionManager manager)
        {
            if (isDefused) { UIManager.Instance?.ShowToast("Bomb defused! Grab the key in the compartment.", false); return; }
            OpenModal();
        }

        public void OpenModal()
        {
            EnsureBombModal();
            bombModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            UpdateTimerReadouts();
        }

        public void CloseModal()
        {
            if (bombModal != null) bombModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal) GameManager.Instance.SetState(GameState.Playing);
        }

        private void EnsureTimerHud()
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            Transform hud = canvas != null ? canvas.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage22TimerCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -44f); rt.sizeDelta = new Vector2(260f, 54f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;
            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tRt = tGo.GetComponent<RectTransform>(); tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one; tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            timerHudText = tGo.GetComponent<TextMeshProUGUI>();
            timerHudText.fontSize = 24f; timerHudText.alignment = TextAlignmentOptions.Center;
        }

        private void EnsureBombModal()
        {
            if (bombModal != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            bombModal = new GameObject("Stage22BombPanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            bombModal.transform.SetParent(canvas.transform, false);
            var r = bombModal.GetComponent<RectTransform>(); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            bombModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(bombModal.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(740f, 440f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            modalTimerText = MakeTxt(card.transform, "03:00", 48f, Palette.DangerRed, new Vector2(0.08f, 0.72f), new Vector2(0.92f, 0.92f));
            modalStatusText = MakeTxt(card.transform, "Cut wires in order from lab documents", 20f, Palette.IvoryText, new Vector2(0.08f, 0.56f), new Vector2(0.92f, 0.70f));

            (string col, Color bg)[] btns = { ("Blue", Palette.WireBlue), ("Yellow", Palette.BookYellow), ("Green", Palette.WireGreen), ("Red", Palette.WireRed) };
            for (int i = 0; i < btns.Length; i++)
            {
                string c = btns[i].col;
                MakeBtn(card.transform, c.ToUpperInvariant(), new Vector2((i - 1.5f) * 168f, -20f), new Vector2(150f, 84f), btns[i].bg, () => CutWire(c, out _));
            }
            MakeBtn(card.transform, "CLOSE", new Vector2(0f, -155f), new Vector2(220f, 52f), Palette.ObsidianBg, CloseModal);
        }

        private static TextMeshProUGUI MakeTxt(Transform p, string t, float sz, Color c, Vector2 aMin, Vector2 aMax)
        {
            var go = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = go.GetComponent<TextMeshProUGUI>(); tmp.text = t; tmp.fontSize = sz; tmp.color = c; tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }

        private static void MakeBtn(Transform p, string txt, Vector2 pos, Vector2 size, Color bg, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject(txt, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            go.GetComponent<UnityEngine.UI.Image>().color = bg;
            MakeTxt(go.transform, txt, 20f, Palette.ObsidianBg, Vector2.zero, Vector2.one);
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
