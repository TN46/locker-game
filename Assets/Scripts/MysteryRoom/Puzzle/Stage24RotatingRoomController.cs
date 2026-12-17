using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage24RotatingRoomController : InteractiveObject
    {
        [SerializeField] private Transform rotatingChamberPivot;
        [SerializeField] private Transform metalBall;
        [SerializeField] private Transform targetHoleMarker;
        [SerializeField] private Transform compartmentDoor;
        [SerializeField] private KeyItem rewardKey;

        // Logical gravity-driven rotation states: step through Clue sequence 90 -> 180 -> 270 -> 180 to sink ball!
        public static readonly int[] RequiredSequence = { 90, 180, 270, 180 };
        private static readonly int[] TargetSequence = RequiredSequence;
        private int currentAngleDeg;
        private int sequenceIndex;
        private bool isSolved;
        private GameObject rotModal;
        private TextMeshProUGUI angleTxt;
        private TextMeshProUGUI hudRotTxt;

        private void Start()
        {
            EnsureHudControls();
            RefreshModal();
        }

        public int CurrentAngleDegrees => currentAngleDeg;
        public bool IsSolved => isSolved;
        public override string ActionLabel => isSolved ? "Room Stabilized" : $"Rotate Room ({currentAngleDeg}°)";

        public void ConfigureRotatingRoom(Transform pivot, Transform ball, Transform hole, Transform door, KeyItem keyItem)
        {
            rotatingChamberPivot = pivot; metalBall = ball; targetHoleMarker = hole; compartmentDoor = door; rewardKey = keyItem;
            objectName = "Gyro Room Wheel"; canInspect = false; maxInteractDistance = 3.8f;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        public void RotateRoomToStep(int deg)
        {
            if (isSolved) return;
            currentAngleDeg = ((deg % 360) + 360) % 360;
            AudioManager.Instance?.PlaySfx(SfxType.GravityShift);
            StopAllCoroutines();
            if (rotatingChamberPivot != null)
            {
                if (gameObject.activeInHierarchy) StartCoroutine(RotateVisualRoutine(currentAngleDeg));
                else rotatingChamberPivot.localRotation = Quaternion.Euler(0f, 0f, currentAngleDeg);
            }

            if (currentAngleDeg == TargetSequence[sequenceIndex])
            {
                sequenceIndex++;
                UpdateBallRoll(sequenceIndex);
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
                if (sequenceIndex >= TargetSequence.Length)
                {
                    isSolved = true;
                    StageObjectiveHUD.Instance?.SetStepCompleted(1);
                    CloseModal();
                    StartCoroutine(OpenCompartmentRoutine());
                }
            }
            else if (currentAngleDeg != 0)
            {
                // Wrong rotation slips ball back to start
                sequenceIndex = currentAngleDeg == TargetSequence[0] ? 1 : 0;
                UpdateBallRoll(sequenceIndex);
            }
            RefreshModal();
        }

        private void UpdateBallRoll(int stage)
        {
            if (metalBall == null || targetHoleMarker == null) return;
            float frac = (float)stage / TargetSequence.Length;
            metalBall.localPosition = Vector3.Lerp(new Vector3(-1.4f, 0.25f, 0f), targetHoleMarker.localPosition, frac);
        }

        private IEnumerator RotateVisualRoutine(int deg)
        {
            Quaternion src = rotatingChamberPivot.localRotation;
            Quaternion dst = Quaternion.Euler(0f, 0f, deg * 0.25f); // clean visual tilt feedback without nauseating player
            float t = 0f;
            while (t < 0.35f) { t += Time.deltaTime; rotatingChamberPivot.localRotation = Quaternion.Slerp(src, dst, t / 0.35f); yield return null; }
        }

        private IEnumerator OpenCompartmentRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Ball reached target! Key compartment opened!", false, 3.2f);
            if (compartmentDoor != null)
            {
                Vector3 src = compartmentDoor.localPosition; Vector3 dst = src + new Vector3(0f, 0f, 0.35f);
                float t = 0f;
                while (t < 0.65f) { t += Time.deltaTime; compartmentDoor.localPosition = Vector3.Lerp(src, dst, t / 0.65f); yield return null; }
            }
            if (rewardKey != null) rewardKey.SetRevealed(true);
        }

        public string GetNextRotationHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey("key_stage24_rot"))
                    return "Collect the Golden Key revealed by the fallen metal ball.";
                return "Use the Golden Key to unlock the Stage 24 locker.";
            }
            return $"Rotate the room to {TargetSequence[Mathf.Clamp(sequenceIndex, 0, TargetSequence.Length - 1)]}° next (Step {sequenceIndex + 1}/4).";
        }

        public override void Interact(InteractionManager manager)
        {
            if (isSolved) { UIManager.Instance?.ShowToast("Compartment open — collect the Golden Key!", false); return; }
            OpenModal();
        }

        public void OpenModal()
        {
            EnsureModal(); rotModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            RefreshModal();
        }

        public void CloseModal()
        {
            if (rotModal != null) rotModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal) GameManager.Instance.SetState(GameState.Playing);
        }

        private void RefreshModal()
        {
            string info = $"ROOM ROTATION: {currentAngleDeg}°  |  Ball Progress: {sequenceIndex} / 4";
            if (angleTxt != null) angleTxt.text = $"ROOM ROTATION: {currentAngleDeg}°\nBall Progress: {sequenceIndex} / 4";
            if (hudRotTxt != null) hudRotTxt.text = isSolved ? "GYRO SOLVED! Collect Key on Left!" : info;
        }

        private void EnsureHudControls()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;

            var card = new GameObject("Stage24RotateHudCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -110f); rt.sizeDelta = new Vector2(560f, 128f);
            card.GetComponent<UnityEngine.UI.Image>().color = new Color(0.08f, 0.10f, 0.15f, 0.92f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.65f);

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tRt = tGo.GetComponent<RectTransform>(); tRt.anchorMin = new Vector2(0, 0.56f); tRt.anchorMax = Vector2.one; tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            hudRotTxt = tGo.GetComponent<TextMeshProUGUI>(); hudRotTxt.fontSize = 19f; hudRotTxt.fontStyle = FontStyles.Bold; hudRotTxt.color = Palette.BrassHighlight; hudRotTxt.alignment = TextAlignmentOptions.Center;

            int[] angles = { 90, 180, 270 };
            for (int i = 0; i < 3; i++)
            {
                int deg = angles[i];
                var bGo = new GameObject($"HudBtn_{deg}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
                bGo.transform.SetParent(card.transform, false);
                var bRt = bGo.GetComponent<RectTransform>();
                bRt.anchoredPosition = new Vector2((i - 1) * 176f, -26f); bRt.sizeDelta = new Vector2(162f, 58f);
                bGo.GetComponent<UnityEngine.UI.Image>().color = Palette.BrassAccent;
                bGo.AddComponent<Outline>().effectColor = Palette.ObsidianBg;
                var lGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); lGo.transform.SetParent(bGo.transform, false);
                var lRt = lGo.GetComponent<RectTransform>(); lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one; lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
                var l = lGo.GetComponent<TextMeshProUGUI>(); l.text = $"ROTATE {deg}°"; l.fontSize = 19f; l.fontStyle = FontStyles.Bold; l.color = Palette.ObsidianBg; l.alignment = TextAlignmentOptions.Center;
                bGo.GetComponent<Button>().onClick.AddListener(() => RotateRoomToStep(deg));
            }
        }

        private void EnsureModal()
        {
            if (rotModal != null) return;
            Canvas c = FindAnyObjectByType<Canvas>(); if (c == null) return;
            rotModal = new GameObject("Stage24RotatePanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            rotModal.transform.SetParent(c.transform, false);
            var rt = rotModal.GetComponent<RectTransform>(); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            rotModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(rotModal.transform, false); card.GetComponent<RectTransform>().sizeDelta = new Vector2(680f, 400f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            var tGo = new GameObject("A", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tRt = tGo.GetComponent<RectTransform>(); tRt.anchorMin = new Vector2(0.06f, 0.65f); tRt.anchorMax = new Vector2(0.94f, 0.92f); tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            angleTxt = tGo.GetComponent<TextMeshProUGUI>(); angleTxt.fontSize = 26f; angleTxt.color = Palette.BrassHighlight; angleTxt.alignment = TextAlignmentOptions.Center;

            int[] angles = { 90, 180, 270 };
            for (int i = 0; i < 3; i++)
            {
                int deg = angles[i];
                var bGo = new GameObject($"Btn_{deg}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
                bGo.transform.SetParent(card.transform, false);
                bGo.GetComponent<RectTransform>().anchoredPosition = new Vector2((i - 1) * 212f, -12f);
                bGo.GetComponent<RectTransform>().sizeDelta = new Vector2(198f, 84f);
                bGo.GetComponent<UnityEngine.UI.Image>().color = Palette.BrassAccent;
                bGo.AddComponent<Outline>().effectColor = Palette.BrassHighlight;
                var lGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); lGo.transform.SetParent(bGo.transform, false);
                var lRt = lGo.GetComponent<RectTransform>(); lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one; lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
                var l = lGo.GetComponent<TextMeshProUGUI>(); l.text = $"ROTATE {deg}°"; l.fontSize = 23f; l.fontStyle = FontStyles.Bold; l.color = Palette.ObsidianBg; l.alignment = TextAlignmentOptions.Center;
                bGo.GetComponent<Button>().onClick.AddListener(() => RotateRoomToStep(deg));
            }

            var clGo = new GameObject("Close", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            clGo.transform.SetParent(card.transform, false);
            clGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -140f); clGo.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 52f);
            clGo.GetComponent<UnityEngine.UI.Image>().color = Palette.ObsidianBg;
            var clL = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); clL.transform.SetParent(clGo.transform, false);
            var clRt = clL.GetComponent<RectTransform>(); clRt.anchorMin = Vector2.zero; clRt.anchorMax = Vector2.one; clRt.offsetMin = Vector2.zero; clRt.offsetMax = Vector2.zero;
            var clT = clL.GetComponent<TextMeshProUGUI>(); clT.text = "CLOSE"; clT.fontSize = 20f; clT.color = Palette.IvoryText; clT.alignment = TextAlignmentOptions.Center;
            clGo.GetComponent<Button>().onClick.AddListener(CloseModal);
        }
    }
}
