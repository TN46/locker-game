using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage31TimeLoopController : MonoBehaviour
    {
        public const string FinalPassword = "3852";

        [SerializeField] private Stage31LoopClueObject[] clueObjects = new Stage31LoopClueObject[3];
        [SerializeField] private PasswordLockController passwordLock;

        private float loopTimer = 60f;
        private int currentPhase = 1; // cycles 1 -> 2 -> 3 -> 1
        private int totalLoopsCompleted;
        private string[] discoveredParts = new string[3];
        private TextMeshProUGUI hudTxt;

        public float LoopTimer => loopTimer;
        public int CurrentPhase => currentPhase;
        public int TotalLoopsCompleted => totalLoopsCompleted;

        public void ConfigureTimeLoop(Stage31LoopClueObject[] clues, PasswordLockController lockCtrl)
        {
            clueObjects = clues;
            passwordLock = lockCtrl;
        }

        private void Start()
        {
            if (SaveManager.Instance != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    string saved = SaveManager.Instance.GetPersistentClue(i);
                    if (!string.IsNullOrEmpty(saved)) discoveredParts[i] = saved;
                }
            }
            ApplyPhaseVisibility();
            EnsureHud();
            RefreshHud();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            loopTimer -= Time.deltaTime;
            if (loopTimer <= 0f)
            {
                AdvanceLoop();
            }
            RefreshHud();
        }

        public void AdvanceLoop()
        {
            loopTimer = 60f;
            totalLoopsCompleted++;
            currentPhase = (currentPhase % 3) + 1;
            ApplyPhaseVisibility();
            AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            UIManager.Instance?.ShowToast($"TIME LOOP #{totalLoopsCompleted + 1} (Phase {currentPhase}) — Clues preserved!", false, 2.8f);
            RefreshHud();
        }

        public void DiscoverLoopClue(Stage31LoopClueObject obj)
        {
            if (obj == null || obj.RequiredPhase != currentPhase) return;
            int slot = Mathf.Clamp(obj.ClueSlotIndex, 0, 2);
            discoveredParts[slot] = obj.ClueDigits;
            SaveManager.Instance?.SetPersistentClue(slot, obj.ClueDigits);
            StageObjectiveHUD.Instance?.SetStepCompleted(slot);
            AudioManager.Instance?.PlaySfx(SfxType.KeyPickup);
            UIManager.Instance?.ShowToast($"Saved Loop {currentPhase} Clue: '{obj.ClueDigits}' (Persists across resets!)", false, 3.2f);
            RefreshHud();
        }

        private void ApplyPhaseVisibility()
        {
            if (clueObjects == null) return;
            for (int i = 0; i < clueObjects.Length; i++)
                if (clueObjects[i] != null) clueObjects[i].UpdatePhaseVisibility(currentPhase);
        }

        public string GetNextTimeLoopHint()
        {
            for (int i = 0; i < 3; i++)
            {
                if (string.IsNullOrEmpty(discoveredParts[i]))
                    return $"Wait for or shift to Loop Phase {i + 1} to inspect Temporal Relic #{i + 1}.";
            }
            return $"Your clue: Combine all 3 Loop clues -> Locker password is {FinalPassword}.";
        }

        private void RefreshHud()
        {
            if (hudTxt == null) return;
            string p0 = string.IsNullOrEmpty(discoveredParts[0]) ? "__" : discoveredParts[0];
            string p1 = string.IsNullOrEmpty(discoveredParts[1]) ? "_" : discoveredParts[1];
            string p2 = string.IsNullOrEmpty(discoveredParts[2]) ? "_" : discoveredParts[2];
            hudTxt.text = $"TIME LOOP PHASE {currentPhase}/3 — RESET IN {Mathf.CeilToInt(loopTimer)}s\nSAVED TIMELINE CLUES: [{p0}] [{p1}] [{p2}]";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("TimeLoopCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -108f); rt.sizeDelta = new Vector2(540f, 126f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.06f, 0.16f, 0.92f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.60f);

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0, 0.46f); tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 17f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.HoloCyan; hudTxt.alignment = TextAlignmentOptions.Center;

            var btnGo = new GameObject("ShiftLoopBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(card.transform, false);
            var br = btnGo.GetComponent<RectTransform>(); br.anchoredPosition = new Vector2(0f, -30f); br.sizeDelta = new Vector2(280f, 50f);
            btnGo.GetComponent<Image>().color = new Color(0.24f, 0.16f, 0.44f, 1f);
            btnGo.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.65f);
            var lGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            lGo.transform.SetParent(btnGo.transform, false);
            var lr = lGo.GetComponent<RectTransform>(); lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
            var lt = lGo.GetComponent<TextMeshProUGUI>(); lt.text = "SHIFT LOOP PHASE"; lt.fontSize = 17f; lt.fontStyle = FontStyles.Bold; lt.color = Palette.IvoryText; lt.alignment = TextAlignmentOptions.Center;
            btnGo.GetComponent<Button>().onClick.AddListener(AdvanceLoop);
        }
    }
}
