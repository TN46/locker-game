using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage51TempleSandController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string BrushId = "item_stage51_brush";
        public static readonly string[] FragmentIds = { "item_stage51_frag0", "item_stage51_frag1", "item_stage51_frag2" };
        public const string KeyId = "key_stage51_temple";
        public const int TargetSpotIndex = 2; // Marker #3 (0-based 2)

        [SerializeField] private GameObject[] sandMounds = new GameObject[4];
        [SerializeField] private KeyItem[] fragments = new KeyItem[3];
        [SerializeField] private KeyItem rewardKey;

        private readonly bool[] moundCleared = new bool[4];
        private bool mapReconstructed;
        private bool vaultRevealed;
        private TextMeshProUGUI hudTxt;

        public bool MapReconstructed => mapReconstructed;
        public bool VaultRevealed => vaultRevealed;

        public void ConfigureTemple(GameObject[] mounds, KeyItem[] frags, KeyItem keyItem)
        {
            sandMounds = mounds;
            fragments = frags;
            rewardKey = keyItem;
            if (fragments != null)
                for (int i = 0; i < fragments.Length; i++) if (fragments[i] != null) fragments[i].SetRevealed(false);
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool BrushSandMound(int idx)
        {
            if (idx < 0 || idx >= 4 || moundCleared[idx]) return true;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(BrushId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Find and collect the Excavation Brush before sweeping sand!", true, 2.5f);
                return false;
            }

            moundCleared[idx] = true;
            if (sandMounds != null && idx < sandMounds.Length && sandMounds[idx] != null)
                sandMounds[idx].SetActive(false);

            AudioManager.Instance?.PlaySfx(SfxType.ChiselBrush);
            if (idx < 3 && fragments != null && idx < fragments.Length && fragments[idx] != null)
            {
                fragments[idx].SetRevealed(true);
                UIManager.Instance?.ShowToast($"Sand Cleared! Uncovered Map Fragment #{idx + 1}!", false, 2.5f);
            }
            else
            {
                UIManager.Instance?.ShowToast("Sand Cleared! Revealed inscription: 'Vault rests beneath Sun Pillar #3.'", false, 3.0f);
            }
            RefreshUi();
            return true;
        }

        public bool ReconstructMap()
        {
            if (mapReconstructed) return true;
            if (InventoryManager.Instance == null) return false;
            for (int i = 0; i < 3; i++)
            {
                if (!InventoryManager.Instance.HasKey(FragmentIds[i]))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast($"Missing Map Fragment #{i + 1}! Brush more sand mounds.", true, 2.5f);
                    return false;
                }
            }
            for (int i = 0; i < 3; i++) InventoryManager.Instance.MarkKeyUsed(FragmentIds[i]);
            InventoryManager.Instance.MarkKeyUsed(BrushId);
            mapReconstructed = true;
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Ancient Map Complete! X marks Vault Spot #3!", false, 3.5f);
            RefreshUi();
            return true;
        }

        public bool ExcavateTargetSpot(int spotIdx)
        {
            if (vaultRevealed) return true;
            if (!mapReconstructed)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Reconstruct the 3-piece ancient map at the central table first!", true, 2.5f);
                return false;
            }
            if (spotIdx != TargetSpotIndex)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast($"Spot #{spotIdx + 1} is solid bedrock! Check the reconstructed map (#3).", true, 2.5f);
                return false;
            }

            vaultRevealed = true;
            if (rewardKey != null) rewardKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Underground Vault Opened! Collect the Temple Key!", false, 3.5f);
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (vaultRevealed)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Temple Golden Key from Vault Marker #3.";
                return "Use the Temple Golden Key on the locker keyhole.";
            }
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(BrushId))
                return level == 1 ? "Look for an excavation tool on the expedition crate." : "Collect the Excavation Brush on the crate.";

            if (!mapReconstructed)
            {
                for (int i = 0; i < 4; i++)
                    if (!moundCleared[i])
                        return level == 1 ? "Use your brush on the buried sand mounds." : $"Brush Sand Mound #{i + 1}.";
                for (int i = 0; i < 3; i++)
                    if (!InventoryManager.Instance.HasKey(FragmentIds[i]))
                        return $"Collect Map Fragment #{i + 1} from the cleared mound.";
                return "Approach the Map Reconstruction Table to assemble all 3 fragments.";
            }
            return level == 1 ? "Follow the completed map coordinate to the Sun Pillar spot." : "Excavate Vault Marker #3.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            int cleared = 0;
            for (int i = 0; i < 4; i++) if (moundCleared[i]) cleared++;
            hudTxt.text = vaultRevealed
                ? "VAULT UNEARTHED — Collect Temple Key!"
                : $"TEMPLE EXCAVATION | Sand Cleared: {cleared}/4 | Map: {(mapReconstructed ? "COMPLETE (Spot #3)" : "Incomplete")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage51HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(580f, 76f);
            card.GetComponent<Image>().color = new Color(0.12f, 0.10f, 0.06f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.MuseumSandstone;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
