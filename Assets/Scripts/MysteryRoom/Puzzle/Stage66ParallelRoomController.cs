using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage66ParallelRoomController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string RealityKeyId = "item_stage66_rkey";
        public const string ParallelCode = "4692";

        [SerializeField] private GameObject realityAGroup;
        [SerializeField] private GameObject realityBGroup;
        [SerializeField] private Transform movableBlockA;
        [SerializeField] private TextMeshPro bridgeClueTxtB;
        [SerializeField] private TextMeshPro chestClueTxtB;

        private bool inRealityB;
        private bool bridgeBuilt;
        private bool chestOpened;
        private TextMeshProUGUI hudTxt;

        public bool InRealityB => inRealityB;
        public bool BridgeBuilt => bridgeBuilt;
        public bool ChestOpened => chestOpened;

        public void ConfigureParallel(GameObject grpA, GameObject grpB, Transform blockA, TextMeshPro bridgeTxt, TextMeshPro chestTxt)
        {
            realityAGroup = grpA;
            realityBGroup = grpB;
            movableBlockA = blockA;
            bridgeClueTxtB = bridgeTxt;
            chestClueTxtB = chestTxt;
            if (realityAGroup != null) realityAGroup.SetActive(true);
            if (realityBGroup != null) realityBGroup.SetActive(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void ToggleReality()
        {
            inRealityB = !inRealityB;
            if (realityAGroup != null) realityAGroup.SetActive(!inRealityB);
            if (realityBGroup != null) realityBGroup.SetActive(inRealityB);
            AudioManager.Instance?.PlaySfx(SfxType.RealityShift);
            UIManager.Instance?.ShowToast($"Shifted to REALITY {(inRealityB ? "B (Shadow Realm)" : "A (Prime Room)")}!", false, 2.0f);
            RefreshUi();
        }

        public bool MoveRealityABlock()
        {
            if (bridgeBuilt) return true;
            if (inRealityB)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("You can only shift the Heavy Block inside Reality A!", true, 2.4f);
                return false;
            }
            bridgeBuilt = true;
            if (movableBlockA != null) movableBlockA.localPosition += new Vector3(1.5f, 0f, 0f);
            if (bridgeClueTxtB != null) bridgeClueTxtB.text = "BRIDGE CIPHER: 46__";
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            UIManager.Instance?.ShowToast("Stone Block Shifted! A Bridge formed in Reality B ('46__')!", false, 3.4f);
            RefreshUi();
            return true;
        }

        public bool OpenRealityBChest()
        {
            if (chestOpened) return true;
            if (!inRealityB)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Shift to Reality B to access the Parallel Chest!", true, 2.4f);
                return false;
            }
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(RealityKeyId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect the Reality Key inside Reality A first!", true, 2.4f);
                return false;
            }
            InventoryManager.Instance.MarkKeyUsed(RealityKeyId);
            chestOpened = true;
            if (chestClueTxtB != null) chestClueTxtB.text = "CHEST CIPHER: __92";
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast($"Parallel Chest Opened! Second Half: '__92' (Combined: {ParallelCode})!", false, 3.8f);
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (bridgeBuilt && chestOpened) return $"Your clue: Combine Bridge ('46') + Chest ('92') = {ParallelCode} on the locker keypad.";
            if (!bridgeBuilt)
                return level == 1 ? "Actions in Reality A physically reshape Reality B." : "In Reality A, move the Heavy Stone Block to reveal '46__' in Reality B.";
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(RealityKeyId))
                return "Collect the Reality Key on the pedestal in Reality A.";
            return "Shift to Reality B (SHIFT button) and unlock the Parallel Chest to reveal '__92'.";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"REALITY: {(inRealityB ? "B (SHADOW)" : "A (PRIME)")} | BRIDGE(46): {(bridgeBuilt ? "Yes" : "No")} | CHEST(92): {(chestOpened ? "Yes" : "No")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage66HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(600f, 134f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.13f, 0.16f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.ParallelCyan;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.ParallelCyan; hudTxt.alignment = TextAlignmentOptions.Center;

            var g = new GameObject("ShiftBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(card.transform, false);
            var brt = g.GetComponent<RectTransform>(); brt.anchoredPosition = new Vector2(0f, -34f); brt.sizeDelta = new Vector2(280f, 54f);
            g.GetComponent<Image>().color = new Color(0.08f, 0.28f, 0.36f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.ParallelCyan;
            g.GetComponent<Button>().onClick.AddListener(ToggleReality);
            var lt = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            lt.transform.SetParent(g.transform, false);
            var ltr = lt.GetComponent<RectTransform>(); ltr.anchorMin = Vector2.zero; ltr.anchorMax = Vector2.one; ltr.offsetMin = Vector2.zero; ltr.offsetMax = Vector2.zero;
            var tx = lt.GetComponent<TextMeshProUGUI>(); tx.text = "SHIFT REALITY (A <-> B)"; tx.fontSize = 16.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
