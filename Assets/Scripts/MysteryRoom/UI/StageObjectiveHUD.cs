using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Upgrades Stages 21-40 UX with a sleek cinematic Stage Intro modal (dismissed via Continue),
    /// compact real-time Objective step checklist with checkmarks, and center-screen interaction hint.
    /// Does NOT appear on Stages 1-20 (preserving Stages 1-20 UI untouched).
    /// </summary>
    public class StageObjectiveHUD : MonoBehaviour
    {
        public static StageObjectiveHUD Instance { get; private set; }

        [SerializeField] private int stageNumber = 21;
        [SerializeField] private string stageTitle = "";
        [SerializeField] private string mysteryIntroDescription = "";
        [SerializeField] private string[] objectiveSteps;
        [SerializeField] private int currentStepIndex = 0;

        private GameObject introPanel;
        private TextMeshProUGUI checklistText;
        private TextMeshProUGUI centerCueText;
        private GameObject centerCueRoot;

        public bool IsIntroOpen => introPanel != null && introPanel.activeSelf;

        public void ConfigureObjectiveHud(int stageNum, string title, string introDesc, string[] steps)
        {
            stageNumber = stageNum;
            stageTitle = title;
            mysteryIntroDescription = introDesc;
            objectiveSteps = steps ?? new string[0];
            currentStepIndex = 0;
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            BuildOverlayUI();
            RefreshChecklist();
        }

        private void Update()
        {
            if (centerCueRoot == null || centerCueText == null || InteractionManager.Instance == null) return;
            InteractiveObject target = InteractionManager.Instance.CurrentTarget;
            bool show = target != null && (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing);
            centerCueRoot.SetActive(show);
            if (show)
            {
                string label = target.ActionLabel;
                if (label.Contains("Pick Up") || label.Contains("Collect"))
                    centerCueText.text = $"Press to Collect: {target.ObjectName}";
                else if (label.Contains("Inspect"))
                    centerCueText.text = $"Tap to Inspect: {target.ObjectName}";
                else
                    centerCueText.text = $"Tap Interact: {label}";
            }
        }

        public void SetStepCompleted(int completedStepIdx)
        {
            if (completedStepIdx + 1 > currentStepIndex)
            {
                currentStepIndex = Mathf.Clamp(completedStepIdx + 1, 0, objectiveSteps != null ? objectiveSteps.Length : 0);
                RefreshChecklist();
            }
        }

        public void DismissIntro()
        {
            if (introPanel != null) introPanel.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void RefreshChecklist()
        {
            if (checklistText == null || objectiveSteps == null) return;
            List<string> lines = new List<string>();
            for (int i = 0; i < objectiveSteps.Length; i++)
            {
                if (i < currentStepIndex) lines.Add($"<color=#38B87C>[DONE]</color> {objectiveSteps[i]}");
                else if (i == currentStepIndex) lines.Add($"<color=#F6CF7A><b>> {objectiveSteps[i]}</b></color>");
                else lines.Add($"<color=#9AA3B2>  {objectiveSteps[i]}</color>");
            }
            checklistText.text = string.Join("\n", lines);
        }

        private void BuildOverlayUI()
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            Transform hud = canvas != null ? canvas.transform.Find("HUDPanel") : null;
            if (hud == null) return;

            // 1. Compact Top-Left Objective Checklist right below Stage Badge
            var listCard = new GameObject("ObjectiveChecklistCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            listCard.transform.SetParent(hud, false);
            var lRt = listCard.GetComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0f, 1f); lRt.anchorMax = new Vector2(0f, 1f);
            lRt.anchoredPosition = new Vector2(236f, -126f);
            lRt.sizeDelta = new Vector2(432f, 92f);
            listCard.GetComponent<UnityEngine.UI.Image>().color = new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.72f);

            var txtGo = new GameObject("ChecklistTxt", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(listCard.transform, false);
            var tRt = txtGo.GetComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0.04f, 0.06f); tRt.anchorMax = new Vector2(0.96f, 0.94f);
            tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            checklistText = txtGo.GetComponent<TextMeshProUGUI>();
            checklistText.fontSize = 14f; checklistText.alignment = TextAlignmentOptions.TopLeft;
            checklistText.raycastTarget = false;

            // 2. Center Reticle Prompt Cue
            centerCueRoot = new GameObject("CenterContextCue", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            centerCueRoot.transform.SetParent(hud, false);
            var cRt = centerCueRoot.GetComponent<RectTransform>();
            cRt.anchoredPosition = new Vector2(0f, -44f);
            cRt.sizeDelta = new Vector2(360f, 34f);
            centerCueRoot.GetComponent<UnityEngine.UI.Image>().color = new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.76f);
            centerCueRoot.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            var cueTxtGo = new GameObject("CueTxt", typeof(RectTransform), typeof(TextMeshProUGUI));
            cueTxtGo.transform.SetParent(centerCueRoot.transform, false);
            var ctRt = cueTxtGo.GetComponent<RectTransform>();
            ctRt.anchorMin = Vector2.zero; ctRt.anchorMax = Vector2.one; ctRt.offsetMin = Vector2.zero; ctRt.offsetMax = Vector2.zero;
            centerCueText = cueTxtGo.GetComponent<TextMeshProUGUI>();
            centerCueText.fontSize = 15f; centerCueText.color = Palette.BrassHighlight; centerCueText.alignment = TextAlignmentOptions.Center;
            centerCueText.raycastTarget = false;
            centerCueRoot.SetActive(false);

            // 3. Cinematic Stage Introduction Banner (dismissible with Continue)
            introPanel = new GameObject("StageIntroModal", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            introPanel.transform.SetParent(canvas.transform, false);
            var iRt = introPanel.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero; iRt.anchorMax = Vector2.one; iRt.offsetMin = Vector2.zero; iRt.offsetMax = Vector2.zero;
            introPanel.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("IntroCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(introPanel.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(780f, 410f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            MakeTmp(card.transform, $"STAGE {stageNumber}", 22f, Palette.BrassHighlight, new Vector2(0.08f, 0.80f), new Vector2(0.92f, 0.92f));
            MakeTmp(card.transform, stageTitle.ToUpperInvariant(), 32f, Palette.BrassAccent, new Vector2(0.08f, 0.62f), new Vector2(0.92f, 0.80f));
            MakeTmp(card.transform, mysteryIntroDescription, 21f, Palette.IvoryText, new Vector2(0.08f, 0.30f), new Vector2(0.92f, 0.62f));

            var contGo = new GameObject("ContinueBtn", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            contGo.transform.SetParent(card.transform, false);
            contGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -135f);
            contGo.GetComponent<RectTransform>().sizeDelta = new Vector2(280f, 60f);
            contGo.GetComponent<UnityEngine.UI.Image>().color = Palette.BrassAccent;
            MakeTmp(contGo.transform, "CONTINUE", 22f, Palette.ObsidianBg, Vector2.zero, Vector2.one);
            contGo.GetComponent<Button>().onClick.AddListener(DismissIntro);

            introPanel.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
        }

        public void ShowIntro()
        {
            if (introPanel != null) introPanel.SetActive(true);
        }

        private static TextMeshProUGUI MakeTmp(Transform p, string t, float sz, Color c, Vector2 aMin, Vector2 aMax)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = t; tmp.fontSize = sz; tmp.color = c; tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}
