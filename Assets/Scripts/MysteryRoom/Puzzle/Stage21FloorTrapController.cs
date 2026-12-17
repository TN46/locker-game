using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage21FloorTrapController : MonoBehaviour
    {
        public static readonly string[] SafeSequence = { "Crescent", "Trident", "Serpent", "Crown" };

        [SerializeField] private Stage21FloorTrapTile[] tiles = new Stage21FloorTrapTile[8];
        [SerializeField] private KeyItem rewardKey;

        private int currentStep;
        private bool isSolved;
        private GameObject floorHudCard;
        private TextMeshProUGUI statusTxt;

        public int CurrentStep => currentStep;
        public bool IsSolved => isSolved;

        public void ConfigureTrapFloor(Stage21FloorTrapTile[] tileArr, KeyItem keyItem)
        {
            tiles = tileArr; rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHudPanel();
            RefreshUi("Match the Wall Sequence: Step 1 / 4");
        }

        public bool StepOnTile(Stage21FloorTrapTile tile)
        {
            if (isSolved || tile == null) return true;
            if (tile.SymbolName == SafeSequence[currentStep])
            {
                tile.SetStateColor(Palette.EmeraldSuccess);
                currentStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                StageObjectiveHUD.Instance?.SetStepCompleted(currentStep - 1);

                if (currentStep >= SafeSequence.Length)
                {
                    isSolved = true;
                    if (rewardKey != null) rewardKey.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    RefreshUi("ALL SAFE TILES ACTIVATED! Collect Key!");
                    UIManager.Instance?.ShowToast("Safe path complete! Hidden Golden Key revealed!", false, 3.2f);
                }
                else
                {
                    RefreshUi($"Safe! Next Symbol: {currentStep + 1} / {SafeSequence.Length}");
                }
                return true;
            }

            StartCoroutine(TrapTriggerRoutine(tile));
            return false;
        }

        private IEnumerator TrapTriggerRoutine(Stage21FloorTrapTile badTile)
        {
            badTile.SetStateColor(Palette.DangerRed);
            Vector3 orig = badTile.transform.localPosition;
            badTile.transform.localPosition = orig + Vector3.down * 0.14f;
            AudioManager.Instance?.PlaySfx(SfxType.TrapSnap);
            RefreshUi("TRAP TRIGGERED! Sequence Reset.");
            UIManager.Instance?.ShowToast("Trap Tile! Floor snapped & reset!", true, 2.2f);
            yield return new WaitForSeconds(0.55f);

            badTile.transform.localPosition = orig;
            currentStep = 0;
            for (int i = 0; i < tiles.Length; i++) if (tiles[i] != null) tiles[i].SetStateColor(Palette.BrassAccent);
            RefreshUi("Sequence Reset: Step 1 / 4");
        }

        public string GetNextFloorHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey("key_stage21_trap"))
                    return "Collect the revealed Golden Key at the final safe tile.";
                return "Insert the Golden Key into the locker keyhole.";
            }
            return $"Step on the floor tile marked '{SafeSequence[Mathf.Clamp(currentStep, 0, SafeSequence.Length - 1)]}' next.";
        }

        private void RefreshUi(string msg)
        {
            if (statusTxt != null) statusTxt.text = $"FLOOR SEQUENCE ({currentStep}/4)\n{msg}";
        }

        private void EnsureHudPanel()
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            Transform hud = canvas != null ? canvas.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            floorHudCard = new GameObject("Stage21FloorPanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            floorHudCard.transform.SetParent(hud, false);
            var rt = floorHudCard.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -46f); rt.sizeDelta = new Vector2(440f, 64f);
            floorHudCard.GetComponent<UnityEngine.UI.Image>().color = new Color(Palette.CharcoalCard.r, Palette.CharcoalCard.g, Palette.CharcoalCard.b, 0.90f);

            var tGo = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(floorHudCard.transform, false);
            var tRt = tGo.GetComponent<RectTransform>(); tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one; tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
            statusTxt = tGo.GetComponent<TextMeshProUGUI>();
            statusTxt.fontSize = 15f; statusTxt.color = Palette.BrassHighlight; statusTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
