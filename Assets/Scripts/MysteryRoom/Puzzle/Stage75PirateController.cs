using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage75PirateController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] MapPieceIds = { "item_stage75_m0", "item_stage75_m1", "item_stage75_m2", "item_stage75_m3" };
        public const string Key1Id = "key_stage75_k1";
        public const string Key2Id = "key_stage75_k2";
        public static readonly string[] TargetNames = { "Anchor", "Compass", "Crown" };

        [SerializeField] private Transform cannonBarrel;
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;

        private bool mapAssembled;
        private bool plankOpened;
        private int aimIdx;
        private int cannonStep; // Target: 0 (Anchor) -> 1 (Compass) -> 2 (Crown)
        private bool cannonSolved;
        private TextMeshProUGUI hudTxt;

        public bool MapAssembled => mapAssembled;
        public bool PlankOpened => plankOpened;
        public bool CannonSolved => cannonSolved;

        public void ConfigurePirate(Transform barrel, KeyItem k1, KeyItem k2)
        {
            cannonBarrel = barrel;
            key1Item = k1;
            key2Item = k2;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(75))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(75, "map")) { mapAssembled = true; }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(75, "plank")) { plankOpened = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(75, "cannon")) { cannonSolved = true; cannonStep = 3; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public bool AssembleMap()
        {
            if (mapAssembled) return true;
            if (InventoryManager.Instance == null) return false;
            for (int i = 0; i < 4; i++)
            {
                if (!InventoryManager.Instance.HasKey(MapPieceIds[i]))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast($"Collect all 4 Torn Map Pieces (Chest, Drawer, Scroll, Barrel) first ({i}/4)!", true, 2.6f);
                    return false;
                }
            }
            for (int i = 0; i < 4; i++) InventoryManager.Instance.MarkKeyUsed(MapPieceIds[i]);
            mapAssembled = true;
            SaveManager.Instance?.RecordPuzzleSolved(75, "map");
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Map Complete! X marks 'Captain's Loose Floor Plank' — lift it for Key #1!", false, 3.8f);
            RefreshUi();
            return true;
        }

        public bool OpenLoosePlank()
        {
            if (plankOpened) return true;
            if (!mapAssembled)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Just a creaky floorboard — assemble the 4 Map Pieces first!", true, 2.4f);
                return false;
            }
            plankOpened = true;
            SaveManager.Instance?.RecordPuzzleSolved(75, "plank");
            if (key1Item != null) key1Item.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Floor Plank Lifted! Collect Pirate Key #1!", false, 3.6f);
            RefreshUi();
            return true;
        }

        public void AimCannonCycle()
        {
            if (cannonSolved) return;
            aimIdx = (aimIdx + 1) % 3;
            if (cannonBarrel != null) cannonBarrel.localRotation = Quaternion.Euler(0f, (aimIdx - 1) * 18f, 0f);
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            RefreshUi();
        }

        public bool FireCannonAtTarget(int idx)
        {
            if (cannonSolved) return true;
            aimIdx = Mathf.Clamp(idx, 0, 2);
            AudioManager.Instance?.PlaySfx(SfxType.CannonBoom);
            if (idx == cannonStep)
            {
                cannonStep++;
                if (cannonStep >= 3)
                {
                    cannonSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(75, "cannon");
                    if (key2Item != null) key2Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("All 3 Targets Shattered (Anchor -> Compass -> Crown)! Key #2 Revealed!", false, 3.8f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Hit Hanging {TargetNames[idx]}! ({cannonStep}/3)", false, 2.0f);
                }
                RefreshUi();
                return true;
            }
            cannonStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Missed Sequence! Fire in map order: Anchor -> Compass -> Crown.", true, 2.5f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!mapAssembled)
            {
                for (int i = 0; i < 4; i++)
                    if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(MapPieceIds[i]))
                        return level == 1 ? "Search containers (Chest, Desk, Tube, Barrel) for 4 Torn Map Pieces." : $"Collect Torn Map Piece #{i + 1}.";
                return "Approach the Navigation Table to assemble the Treasure Map.";
            }
            if (!plankOpened) return "Interact with the Captain's Loose Floor Plank marked by the map.";
            if (!cannonSolved) return level == 1 ? "Check the Map targets for firing order." : $"Fire the cannon at hanging target: {TargetNames[cannonStep]} ({cannonStep + 1}/3).";
            return "Insert both Pirate Keys into the Treasure Vault's two golden keyholes.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"MAP: {(plankOpened ? "Key #1 Found" : (mapAssembled ? "Check Loose Plank" : "Collect 4 Pieces"))} | CANNON: {cannonStep}/3 (Aim: {TargetNames[aimIdx]})";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage75HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.09f, 0.05f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.GoldAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "AimBtn", new Vector2(-135f, -34f), new Vector2(215f, 52f), "AIM CANNON", AimCannonCycle);
            MakeBtn(card.transform, "FireBtn", new Vector2(135f, -34f), new Vector2(215f, 52f), "FIRE CANNON", () => FireCannonAtTarget(aimIdx));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.28f, 0.16f, 0.09f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.GoldAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
