using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage34PrisonController : MonoBehaviour
    {
        public const string SpoonId = "item_stage34_spoon";
        public const string SecurityKeyId = "key_stage34_guard";

        [SerializeField] private GameObject cellBarsDoor;
        [SerializeField] private Transform loosePanel;
        [SerializeField] private Vector3 checkpointCellPos = new Vector3(0f, 0f, -4.0f);

        private bool cellBreached;
        private bool isPlayerHidden;
        private bool guardDanger;
        private Transform playerTransform;
        private TextMeshProUGUI hudTxt;
        private Image dangerOverlay;

        public bool CellBreached => cellBreached;
        public bool IsPlayerHidden => isPlayerHidden;
        public bool GuardDanger => guardDanger;

        public void ConfigurePrison(GameObject barsDoor, Transform wallPanel, Vector3 startPos)
        {
            cellBarsDoor = barsDoor;
            loosePanel = wallPanel;
            checkpointCellPos = startPos;
        }

        private void Start()
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) playerTransform = pc.transform;
            EnsureHud();
            RefreshHud();
        }

        public void InteractPrisonObject(Stage34PrisonProp prop)
        {
            if (prop == null) return;
            switch (prop.PropType)
            {
                case PrisonObjectType.Spoon:
                    if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(SpoonId))
                    {
                        InventoryManager.Instance.AddKey(new KeyData(SpoonId, "Metal Spoon", "Sturdy steel spoon usable as a makeshift screwdriver.", null, Palette.SilverChrome));
                        AudioManager.Instance?.PlaySfx(SfxType.KeyPickup);
                        UIManager.Instance?.ShowToast("Collected Metal Spoon!", false, 2.4f);
                        prop.gameObject.SetActive(false);
                        StageObjectiveHUD.Instance?.SetStepCompleted(0);
                    }
                    break;

                case PrisonObjectType.LooseWallPanel:
                    if (cellBreached) return;
                    if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(SpoonId))
                    {
                        AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                        UIManager.Instance?.ShowToast("Panel screws are tight! Find something to pry them open.", true, 2.6f);
                        return;
                    }
                    InventoryManager.Instance.MarkKeyUsed(SpoonId);
                    cellBreached = true;
                    if (loosePanel != null) loosePanel.localPosition += new Vector3(0.9f, 0f, 0f);
                    if (cellBarsDoor != null) cellBarsDoor.SetActive(false);
                    StageObjectiveHUD.Instance?.SetStepCompleted(1);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Loose Panel pried open! Cell Escaped — avoid the Guard!", false, 3.2f);
                    break;

                case PrisonObjectType.HidingSpot:
                    isPlayerHidden = !isPlayerHidden;
                    AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                    UIManager.Instance?.ShowToast(isPlayerHidden ? "Hidden from Guard patrol." : "Stepped back into corridor.", false, 2.0f);
                    break;
            }
            RefreshHud();
        }

        public void SetGuardDanger(bool d)
        {
            guardDanger = d;
            if (dangerOverlay != null) dangerOverlay.color = d ? new Color(0.85f, 0.1f, 0.1f, 0.35f) : Color.clear;
            RefreshHud();
        }

        public void OnCaughtByGuard()
        {
            AudioManager.Instance?.PlaySfx(SfxType.AlarmSiren);
            if (playerTransform != null) playerTransform.position = checkpointCellPos;
            isPlayerHidden = false;
            guardDanger = false;
            UIManager.Instance?.ShowToast("Spotted by Prison Guard! Returned to corridor entry.", true, 2.6f);
            RefreshHud();
        }

        public string GetNextPrisonHint()
        {
            if (!cellBreached)
            {
                if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(SpoonId))
                    return "Search your prison cell cot/desk for a Metal Spoon.";
                return "Use the Metal Spoon on the Loose Wall Panel with screws to open the passage.";
            }
            if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(SecurityKeyId))
                return "Sneak past the patrolling Guard (use hiding alcoves) to grab the Security Key.";
            return "Use the Security Key to open the Final Security Locker.";
        }

        private void RefreshHud()
        {
            if (hudTxt == null) return;
            string guardState = isPlayerHidden ? "HIDDEN" : (guardDanger ? "GUARD ALERT!" : "PATROL CLEAR");
            hudTxt.text = $"PRISON ESCAPE — CELL: {(cellBreached ? "ESCAPED" : "LOCKED")}\n{guardState}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;

            var dGo = new GameObject("PrisonDangerFrame", typeof(RectTransform), typeof(Image));
            dGo.transform.SetParent(hud, false);
            var dr = dGo.GetComponent<RectTransform>(); dr.anchorMin = Vector2.zero; dr.anchorMax = Vector2.one; dr.offsetMin = Vector2.zero; dr.offsetMax = Vector2.zero;
            dangerOverlay = dGo.GetComponent<Image>(); dangerOverlay.raycastTarget = false; dangerOverlay.color = Color.clear;

            var card = new GameObject("PrisonHudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -84f); rt.sizeDelta = new Vector2(400f, 58f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.11f, 0.88f);
            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14f; hudTxt.color = Palette.IvoryText; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
