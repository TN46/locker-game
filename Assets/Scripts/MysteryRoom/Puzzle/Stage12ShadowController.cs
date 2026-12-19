using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage12ShadowController : MonoBehaviour
    {
        public const string FlashlightKeyId = "item_stage12_flashlight";

        [SerializeField] private Stage12ShadowObject[] shadowObjects = new Stage12ShadowObject[3];
        [SerializeField] private Transform shadowBoardTransform;
        [SerializeField] private Renderer[] slotStatusIndicators = new Renderer[3];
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
        private TextMeshProUGUI shadowStatusHudLbl;

        public TextMeshPro WallCodeRevealText => wallCodeRevealText;

        public bool IsFlashlightCollected => InventoryManager.Instance != null && InventoryManager.Instance.HasKey(FlashlightKeyId);
        public bool IsFlashlightOn => isFlashlightOn;
        public bool IsSolved => isSolved;

        public void ConfigureShadowPuzzle(Stage12ShadowObject[] objs, TextMeshPro wallCodeTmp, Transform boardTransform = null, Renderer[] slotIndicators = null, GameObject glowObj = null)
        {
            shadowObjects = objs;
            wallCodeRevealText = wallCodeTmp;
            shadowBoardTransform = boardTransform;
            slotStatusIndicators = slotIndicators;
            shadowMatchGlow = glowObj;
            if (wallCodeRevealText != null) wallCodeRevealText.gameObject.SetActive(false);
            if (shadowMatchGlow != null) shadowMatchGlow.SetActive(false);
            RefreshLiveCastShadows();
        }

        private void Start()
        {
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged += OnInventoryChanged;
            AttachCameraFlashlight();
            EnsureHudFlashlightToggle();
            RefreshLiveCastShadows();
        }

        private void OnDestroy()
        {
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged -= OnInventoryChanged;
        }

        public void MoveObjectToSlotWithSwap(Stage12ShadowObject movingObj, int targetSlot)
        {
            if (movingObj == null || shadowObjects == null) return;
            int prevSlot = movingObj.CurrentSlotIndex;
            if (prevSlot != targetSlot)
            {
                for (int i = 0; i < shadowObjects.Length; i++)
                {
                    if (shadowObjects[i] != null && shadowObjects[i] != movingObj && shadowObjects[i].CurrentSlotIndex == targetSlot)
                    {
                        shadowObjects[i].AssignSlotSilent(prevSlot);
                        break;
                    }
                }
                movingObj.AssignSlotSilent(targetSlot);
            }
            EvaluateAlignment();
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
            cameraFlashlight.intensity = 7.5f; cameraFlashlight.range = 14f; cameraFlashlight.spotAngle = 52f;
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
            rt.anchoredPosition = new Vector2(-196f, 282f); rt.sizeDelta = new Vector2(288f, 68f);
            btnGo.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;
            var outline = btnGo.AddComponent<Outline>();
            outline.effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.7f);
            outline.effectDistance = new Vector2(2.5f, -2.5f);

            var lblGo = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            lblGo.transform.SetParent(btnGo.transform, false);
            var lRt = lblGo.GetComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one; lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
            toggleFlashlightLbl = lblGo.GetComponent<TextMeshProUGUI>();
            toggleFlashlightLbl.fontSize = 20f; toggleFlashlightLbl.fontStyle = FontStyles.Bold; toggleFlashlightLbl.color = Palette.BrassHighlight; toggleFlashlightLbl.alignment = TextAlignmentOptions.Center;

            toggleFlashlightHudBtn = btnGo.GetComponent<Button>();
            toggleFlashlightHudBtn.onClick.AddListener(ToggleFlashlight);
            btnGo.SetActive(IsFlashlightCollected);

            // Clean top-center Shadow Alignment / Revealed Code readout once Flashlight is collected
            var card = new GameObject("Stage12ShadowHudCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(hud, false);
            var cRt = card.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 1f); cRt.anchorMax = new Vector2(0.5f, 1f);
            cRt.anchoredPosition = new Vector2(0f, -56f); cRt.sizeDelta = new Vector2(520f, 66f);
            card.GetComponent<UnityEngine.UI.Image>().color = new Color(0.08f, 0.10f, 0.15f, 0.90f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.65f);
            var sGo = new GameObject("S", typeof(RectTransform), typeof(TextMeshProUGUI));
            sGo.transform.SetParent(card.transform, false);
            var sRt = sGo.GetComponent<RectTransform>(); sRt.anchorMin = Vector2.zero; sRt.anchorMax = Vector2.one; sRt.offsetMin = new Vector2(8, 2); sRt.offsetMax = new Vector2(-8, -2);
            shadowStatusHudLbl = sGo.GetComponent<TextMeshProUGUI>();
            shadowStatusHudLbl.fontSize = 18f; shadowStatusHudLbl.fontStyle = FontStyles.Bold; shadowStatusHudLbl.color = Palette.BrassHighlight; shadowStatusHudLbl.alignment = TextAlignmentOptions.Center;
            RefreshHudStatus();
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

        public void RefreshLiveCastShadows()
        {
            if (shadowObjects == null) return;
            // Frame rotated 180 deg Y: local +X = World Left (Slot 0), 0 = Center (Slot 1), local -X = World Right (Slot 2)
            float[] boardSlotLocalX = { 0.80f, 0.0f, -0.80f };
            bool[] slotMatched = { false, false, false };

            for (int i = 0; i < shadowObjects.Length; i++)
            {
                Stage12ShadowObject obj = shadowObjects[i];
                if (obj == null) continue;

                if (obj.IsAligned && isFlashlightOn && obj.TargetSlotIndex >= 0 && obj.TargetSlotIndex < 3)
                {
                    slotMatched[obj.TargetSlotIndex] = true;
                }

                Transform shadowT = obj.LiveCastShadow;
                if (shadowT == null) continue;

                shadowT.gameObject.SetActive(isFlashlightOn);
                if (!isFlashlightOn) continue;

                int sIdx = Mathf.Clamp(obj.CurrentSlotIndex, 0, 2);
                int rot = (obj.CurrentRotSteps % 4 + 4) % 4;
                // Make every 90-degree step visually distinct on the wall stencil:
                // 0 = exact upright match, 1/3 = narrow sideways, 2 = 180° backwards (tilted & mirrored).
                float sx = rot == 0 ? 1.0f : (rot == 2 ? -0.82f : 0.45f);
                float sy = rot == 2 ? 0.88f : 1.0f;
                float tiltZ = rot == 0 ? 0f : (rot == 1 ? 7f : (rot == 2 ? 18f : -7f));
                shadowT.localPosition = new Vector3(boardSlotLocalX[sIdx], 0f, 0.024f);
                shadowT.localScale = new Vector3(sx, sy, 1.0f);
                shadowT.localRotation = Quaternion.Euler(0f, 0f, tiltZ);
            }

            RefreshHudStatus();

            if (slotStatusIndicators != null)
            {
                for (int s = 0; s < slotStatusIndicators.Length && s < 3; s++)
                {
                    if (slotStatusIndicators[s] == null) continue;
                    Color c = slotMatched[s] ? Palette.EmeraldSuccess : Palette.CrimsonAlert;
                    Material m = slotStatusIndicators[s].sharedMaterial;
                    if (Application.isPlaying) m = slotStatusIndicators[s].material;
                    m.color = c;
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", c * 0.8f);
                }
            }
        }

        public void EvaluateAlignment()
        {
            RefreshLiveCastShadows();
            if (isSolved || !isFlashlightOn || shadowObjects == null || shadowObjects.Length < 3) return;
            for (int i = 0; i < shadowObjects.Length; i++) if (shadowObjects[i] == null || !shadowObjects[i].IsAligned) return;

            isSolved = true;
            if (wallCodeRevealText != null)
            {
                wallCodeRevealText.gameObject.SetActive(true);
                wallCodeRevealText.text = "4826";
                wallCodeRevealText.color = Palette.BrassHighlight;
            }
            if (shadowMatchGlow != null) shadowMatchGlow.SetActive(true);
            RefreshHudStatus();
            CloseModal();
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Shadows matched! Wall reveals password: 4826", false, 4.5f);
        }

        private void RefreshHudStatus()
        {
            if (shadowStatusHudLbl == null) return;
            if (isSolved)
            {
                shadowStatusHudLbl.text = "SHADOW CODE REVEALED:  4826";
                shadowStatusHudLbl.color = Palette.EmeraldSuccess;
                return;
            }
            if (!IsFlashlightCollected)
            {
                shadowStatusHudLbl.text = "FIND FLASHLIGHT ON LEFT TABLE";
                shadowStatusHudLbl.color = Palette.BrassHighlight;
                return;
            }
            if (!isFlashlightOn)
            {
                shadowStatusHudLbl.text = "TURN ON FLASHLIGHT (RIGHT BUTTON)";
                shadowStatusHudLbl.color = Palette.BrassHighlight;
                return;
            }
            int alignedCount = 0;
            if (shadowObjects != null)
                for (int i = 0; i < shadowObjects.Length; i++)
                    if (shadowObjects[i] != null && shadowObjects[i].IsAligned) alignedCount++;
            shadowStatusHudLbl.text = $"SHADOW SILHOUETTES MATCHED: {alignedCount} / 3";
            shadowStatusHudLbl.color = Palette.IvoryText;
        }

        public string GetNextArrangementHint()
        {
            for (int i = 0; i < shadowObjects.Length; i++)
                if (shadowObjects[i] != null && !shadowObjects[i].IsAligned)
                    return $"Align {shadowObjects[i].ItemLabel} onto slot #{i + 1} and rotate until it matches the outline.";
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
            string[] slotNames = { "Left (Chair)", "Center (Statue)", "Right (Relic)" };
            string fitText = activeObj.IsAligned
                ? "<color=#38B87C>[ SILHOUETTE MATCHED! ]</color>"
                : "<color=#F6CF7A>Swap slot & tap ROTATE 90° until shadow fits!</color>";
            modalStatus.text = $"{activeObj.ItemLabel}\nSlot: {slotNames[activeObj.CurrentSlotIndex]}   |   Angle: {activeObj.CurrentRotSteps * 90}°\n{fitText}";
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
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(720f, 440f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            var stGo = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            stGo.transform.SetParent(card.transform, false);
            var stRt = stGo.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0.06f, 0.63f); stRt.anchorMax = new Vector2(0.94f, 0.93f); stRt.offsetMin = Vector2.zero; stRt.offsetMax = Vector2.zero;
            modalStatus = stGo.GetComponent<TextMeshProUGUI>();
            modalStatus.fontSize = 22f; modalStatus.color = Palette.BrassHighlight; modalStatus.alignment = TextAlignmentOptions.Center;

            string[] posLabels = { "SWAP LEFT", "SWAP CENTER", "SWAP RIGHT" };
            for (int s = 0; s < 3; s++)
            {
                int slotIdx = s;
                MakeModalBtn(card.transform, posLabels[s], new Vector2((s - 1) * 224f, 10f), new Vector2(208f, 70f), Palette.SlateSurface, () => { activeObj?.SetSlot(slotIdx); RefreshModal(); });
            }
            MakeModalBtn(card.transform, "ROTATE 90°", new Vector2(-128f, -84f), new Vector2(236f, 70f), Palette.BrassAccent, () => { activeObj?.RotateStep(1); RefreshModal(); });
            MakeModalBtn(card.transform, "FLASHLIGHT", new Vector2(128f, -84f), new Vector2(236f, 70f), Palette.EmeraldSuccess, () => { ToggleFlashlight(); RefreshModal(); });
            MakeModalBtn(card.transform, "CLOSE", new Vector2(0f, -168f), new Vector2(250f, 62f), Palette.ObsidianBg, CloseModal);
        }

        private static void MakeModalBtn(Transform parent, string text, Vector2 pos, Vector2 size, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(text, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            go.GetComponent<UnityEngine.UI.Image>().color = bg;
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.65f);
            outline.effectDistance = new Vector2(2f, -2f);
            var tGo = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tRt = tGo.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one; tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            var t = tGo.GetComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = 20f; t.fontStyle = FontStyles.Bold; t.color = bg == Palette.BrassAccent || bg == Palette.EmeraldSuccess ? Palette.ObsidianBg : Palette.IvoryText; t.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(onClick);
        }
    }
}
