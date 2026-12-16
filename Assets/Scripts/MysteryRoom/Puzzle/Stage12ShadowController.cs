using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage12ShadowController : MonoBehaviour
    {
        public const string FlashlightKeyId = "item_stage12_flashlight";

        [SerializeField] private Stage12ShadowObject[] shadowObjects = new Stage12ShadowObject[3];
        [SerializeField] private TextMeshPro wallCodeRevealText;
        [SerializeField] private GameObject shadowMatchGlow;

        private Light cameraFlashlight;
        private bool isFlashlightOn;
        private bool isSolved;
        private GameObject adjustModal;
        private Stage12ShadowObject activeObj;
        private TextMeshProUGUI modalStatus;
        private Button toggleFlashlightHudBtn;
        private TextMeshProUGUI toggleFlashlightLbl;

        public bool IsFlashlightCollected => InventoryManager.Instance != null && InventoryManager.Instance.HasKey(FlashlightKeyId);
        public bool IsFlashlightOn => isFlashlightOn;
        public bool IsSolved => isSolved;

        public void ConfigureShadowPuzzle(Stage12ShadowObject[] objs, TextMeshPro wallCodeTmp, GameObject glowObj = null)
        {
            shadowObjects = objs; wallCodeRevealText = wallCodeTmp; shadowMatchGlow = glowObj;
            if (wallCodeRevealText != null) wallCodeRevealText.gameObject.SetActive(false);
            if (shadowMatchGlow != null) shadowMatchGlow.SetActive(false);
        }

        private void Start()
        {
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged += OnInventoryChanged;
            AttachCameraFlashlight();
            EnsureHudFlashlightToggle();
        }

        private void OnDestroy()
        {
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged -= OnInventoryChanged;
        }

        private void AttachCameraFlashlight()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            GameObject go = new GameObject("PlayerFlashlightSpot");
            go.transform.SetParent(cam.transform, false);
            go.transform.localPosition = new Vector3(0.18f, -0.10f, 0.25f);
            cameraFlashlight = go.AddComponent<Light>();
            cameraFlashlight.type = LightType.Spot;
            cameraFlashlight.color = new Color(1f, 0.96f, 0.85f);
            cameraFlashlight.intensity = 6.5f; cameraFlashlight.range = 12f; cameraFlashlight.spotAngle = 48f;
            cameraFlashlight.shadows = LightShadows.Soft; cameraFlashlight.enabled = false;
        }

        private void EnsureHudFlashlightToggle()
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            Transform hud = canvas != null ? canvas.transform.Find("HUDPanel") : null;
            if (hud == null) return;

            GameObject btnGo = new GameObject("FlashlightHudButton", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            btnGo.transform.SetParent(hud, false);
            var rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f); rt.anchorMax = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-190f, 255f); rt.sizeDelta = new Vector2(240f, 54f);
            btnGo.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            var lblGo = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            lblGo.transform.SetParent(btnGo.transform, false);
            var lRt = lblGo.GetComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one; lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
            toggleFlashlightLbl = lblGo.GetComponent<TextMeshProUGUI>();
            toggleFlashlightLbl.fontSize = 18f; toggleFlashlightLbl.color = Palette.BrassHighlight; toggleFlashlightLbl.alignment = TextAlignmentOptions.Center;

            toggleFlashlightHudBtn = btnGo.GetComponent<Button>();
            toggleFlashlightHudBtn.onClick.AddListener(ToggleFlashlight);
            btnGo.SetActive(IsFlashlightCollected);
        }

        private void OnInventoryChanged()
        {
            if (toggleFlashlightHudBtn != null)
            {
                toggleFlashlightHudBtn.gameObject.SetActive(IsFlashlightCollected);
                if (toggleFlashlightLbl != null) toggleFlashlightLbl.text = isFlashlightOn ? "FLASHLIGHT: ON" : "FLASHLIGHT: OFF";
            }
        }

        public void ToggleFlashlight()
        {
            if (!IsFlashlightCollected) { AudioManager.Instance?.PlaySfx(SfxType.WrongAction); UIManager.Instance?.ShowToast("Find and collect the Flashlight first!", true); return; }
            SetFlashlightOn(!isFlashlightOn);
        }

        public void SetFlashlightOn(bool on)
        {
            if (on && !IsFlashlightCollected) return;
            isFlashlightOn = on;
            if (cameraFlashlight != null) cameraFlashlight.enabled = on;
            if (toggleFlashlightLbl != null) toggleFlashlightLbl.text = on ? "FLASHLIGHT: ON" : "FLASHLIGHT: OFF";
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
            EvaluateAlignment();
        }

        public void EvaluateAlignment()
        {
            if (isSolved || !isFlashlightOn || shadowObjects == null || shadowObjects.Length < 3) return;
            for (int i = 0; i < shadowObjects.Length; i++) if (shadowObjects[i] == null || !shadowObjects[i].IsAligned) return;

            isSolved = true;
            if (wallCodeRevealText != null) { wallCodeRevealText.gameObject.SetActive(true); wallCodeRevealText.text = "4826"; }
            if (shadowMatchGlow != null) shadowMatchGlow.SetActive(true);
            CloseModal();
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Shadows matched! The wall reveals code: 4826!", false, 4.0f);
        }

        public string GetNextArrangementHint()
        {
            for (int i = 0; i < shadowObjects.Length; i++)
                if (shadowObjects[i] != null && !shadowObjects[i].IsAligned)
                    return $"Align {shadowObjects[i].ItemLabel} onto slot #{i + 1} facing 0° toward the shadow wall.";
            return "Shine the flashlight on the wall to reveal code 4826.";
        }

        public void OpenObjectAdjustModal(Stage12ShadowObject obj)
        {
            activeObj = obj; EnsureModal(); adjustModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            RefreshModal();
        }

        public void CloseModal()
        {
            if (adjustModal != null) adjustModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal) GameManager.Instance.SetState(GameState.Playing);
        }

        private void RefreshModal()
        {
            if (modalStatus == null || activeObj == null) return;
            string[] slotNames = { "Left", "Center", "Right" };
            modalStatus.text = $"{activeObj.ItemLabel}\nPosition: {slotNames[activeObj.CurrentSlotIndex]}   |   Angle: {activeObj.CurrentRotSteps * 90}°";
        }

        private void EnsureModal()
        {
            if (adjustModal != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            adjustModal = new GameObject("Stage12ShadowAdjustPanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            adjustModal.transform.SetParent(canvas.transform, false);
            var r = adjustModal.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            adjustModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(adjustModal.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(680f, 420f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            var stGo = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            stGo.transform.SetParent(card.transform, false);
            var stRt = stGo.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0.06f, 0.65f); stRt.anchorMax = new Vector2(0.94f, 0.92f); stRt.offsetMin = Vector2.zero; stRt.offsetMax = Vector2.zero;
            modalStatus = stGo.GetComponent<TextMeshProUGUI>();
            modalStatus.fontSize = 24f; modalStatus.color = Palette.BrassHighlight; modalStatus.alignment = TextAlignmentOptions.Center;

            string[] posLabels = { "MOVE LEFT", "MOVE CENTER", "MOVE RIGHT" };
            for (int s = 0; s < 3; s++)
            {
                int slotIdx = s;
                MakeModalBtn(card.transform, posLabels[s], new Vector2((s - 1) * 205f, 10f), new Vector2(185f, 60f), Palette.SlateSurface, () => { activeObj?.SetSlot(slotIdx); RefreshModal(); });
            }
            MakeModalBtn(card.transform, "ROTATE 90°", new Vector2(-115f, -78f), new Vector2(210f, 60f), Palette.BrassAccent, () => { activeObj?.RotateStep(1); RefreshModal(); });
            MakeModalBtn(card.transform, "FLASHLIGHT", new Vector2(115f, -78f), new Vector2(210f, 60f), Palette.EmeraldSuccess, () => { ToggleFlashlight(); RefreshModal(); });
            MakeModalBtn(card.transform, "CLOSE", new Vector2(0f, -158f), new Vector2(220f, 54f), Palette.ObsidianBg, CloseModal);
        }

        private static void MakeModalBtn(Transform parent, string text, Vector2 pos, Vector2 size, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(text, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            go.GetComponent<UnityEngine.UI.Image>().color = bg;
            var tGo = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one; tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            var t = tGo.GetComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = 18f; t.color = Palette.IvoryText; t.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(onClick);
        }
    }
}
