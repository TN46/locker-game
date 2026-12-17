using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage23InvisibleInkController : MonoBehaviour
    {
        public const string UvFlashlightKeyId = "item_stage23_uv";

        [SerializeField] private Stage23UvSurface[] uvSurfaces;
        private bool isUvOn;
        private Button uvHudBtn;
        private TextMeshProUGUI uvHudLbl;

        public bool IsUvCollected => InventoryManager.Instance != null && InventoryManager.Instance.HasKey(UvFlashlightKeyId);
        public bool IsUvOn => isUvOn;

        public void ConfigureUvPuzzle(Stage23UvSurface[] surfaces) => uvSurfaces = surfaces;

        private void Start()
        {
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged += OnInvChanged;
            EnsureUvHudButton();
        }

        private void OnDestroy()
        {
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged -= OnInvChanged;
        }

        public void ToggleUv()
        {
            if (!IsUvCollected) { UIManager.Instance?.ShowToast("Find the UV Flashlight first!", true); return; }
            SetUvOn(!isUvOn);
        }

        public void SetUvOn(bool on)
        {
            if (on && !IsUvCollected) return;
            isUvOn = on;
            if (uvHudLbl != null) uvHudLbl.text = on ? "UV LIGHT: ON" : "UV LIGHT: OFF";
            AudioManager.Instance?.PlaySfx(SfxType.UiClick);
        }

        public void NotifySurfaceScanned(Stage23UvSurface s)
        {
            StageObjectiveHUD.Instance?.SetStepCompleted(0);
            UIManager.Instance?.ShowToast($"UV Reveal ({s.ObjectName}): {s.HiddenInkText}", false, 3.0f);
        }

        public string GetNextUvHint()
        {
            if (!IsUvCollected) return "Inspect the detective office desk drawer/shelf to find the UV Flashlight.";
            if (!isUvOn) return "Toggle the UV Flashlight ON and scan the office papers, walls, and books.";
            if (uvSurfaces != null)
            {
                for (int i = 0; i < uvSurfaces.Length; i++)
                    if (uvSurfaces[i] != null && !uvSurfaces[i].IsDecoy && !uvSurfaces[i].IsDiscovered)
                        return $"Scan {uvSurfaces[i].ObjectName} with your UV light for a key cipher digit.";
            }
            return "Your clue: The correct detective locker password is 7391.";
        }

        private void OnInvChanged()
        {
            if (uvHudBtn != null)
            {
                uvHudBtn.gameObject.SetActive(IsUvCollected);
                if (uvHudLbl != null) uvHudLbl.text = isUvOn ? "UV LIGHT: ON" : "UV LIGHT: OFF";
            }
        }

        private void EnsureUvHudButton()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var go = new GameObject("UvLightHudBtn", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            go.transform.SetParent(hud, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f); rt.anchorMax = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-196f, 282f); rt.sizeDelta = new Vector2(288f, 68f);
            go.GetComponent<UnityEngine.UI.Image>().color = new Color(0.28f, 0.16f, 0.45f, 1f);
            go.AddComponent<Outline>().effectColor = new Color(0.75f, 0.55f, 1f, 0.7f);
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tRt = tGo.GetComponent<RectTransform>(); tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one; tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            uvHudLbl = tGo.GetComponent<TextMeshProUGUI>(); uvHudLbl.fontSize = 21f; uvHudLbl.fontStyle = FontStyles.Bold; uvHudLbl.color = Palette.IvoryText; uvHudLbl.alignment = TextAlignmentOptions.Center;
            uvHudBtn = go.GetComponent<Button>();
            uvHudBtn.onClick.AddListener(ToggleUv);
            go.SetActive(IsUvCollected);
        }
    }
}
