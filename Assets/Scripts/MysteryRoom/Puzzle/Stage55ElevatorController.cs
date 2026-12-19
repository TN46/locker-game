using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage55ElevatorController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage55_elev";
        private static readonly int[] TargetFloors = { 7, 3, 12 };

        [SerializeField] private KeyItem rewardKey;

        private int stepIndex;
        private bool secretFloorUnlocked;
        private bool arrivedSecretFloor;
        private TextMeshProUGUI hudTxt;
        private int currentFloor = 1;

        public int StepIndex => stepIndex;
        public bool SecretFloorUnlocked => secretFloorUnlocked;
        public bool ArrivedSecretFloor => arrivedSecretFloor;

        public void ConfigureElevator(KeyItem keyItem)
        {
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool SelectFloor(int floor)
        {
            if (arrivedSecretFloor) return true;

            if (floor == -9)
            {
                if (!secretFloorUnlocked)
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast("Floor B9 Locked! Visit the 3 symbol floors in order first.", true, 2.6f);
                    return false;
                }
                currentFloor = -9;
                arrivedSecretFloor = true;
                if (rewardKey != null) rewardKey.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Arrived at Secret Floor B9! Collect the Master Elevator Key!", false, 3.8f);
                RefreshUi();
                return true;
            }

            if (secretFloorUnlocked)
            {
                UIManager.Instance?.ShowToast("B9 is already unlocked! Press B9 on the panel.", false, 2.2f);
                return true;
            }

            if (floor == TargetFloors[stepIndex])
            {
                currentFloor = floor;
                stepIndex++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                string clue = floor switch
                {
                    7 => "Floor 7 (Crown Symbol): Next floor is an odd prime below 5 (Triangle #3).",
                    3 => "Floor 3 (Triangle Symbol): Final floor is at the Zenith (Sun #12).",
                    _ => "Floor 12 (Sun Symbol): Secret Floor B9 UNLOCKED!"
                };
                if (stepIndex >= 3) secretFloorUnlocked = true;
                UIManager.Instance?.ShowToast(clue, false, 3.4f);
                RefreshUi();
                return true;
            }

            stepIndex = 0;
            currentFloor = floor;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast($"Wrong Floor Sequence ({floor})! Sequence Reset (0/3).", true, 2.5f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (arrivedSecretFloor)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Elevator Master Key inside the opened alcove.";
                return "Insert the Elevator Master Key into the locker keyhole.";
            }
            if (secretFloorUnlocked)
                return "Select Secret Floor B9 on the Elevator Panel.";
            if (level == 1) return "Read the Directory Plaque inside the lift linking symbols to floors (Crown -> Triangle -> Sun).";
            return $"Press Floor {TargetFloors[stepIndex]} next (Step {stepIndex + 1}/3).";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = arrivedSecretFloor
                ? "SECRET FLOOR B9 — Collect Elevator Key!"
                : $"FLOOR: {(currentFloor == -9 ? "B9" : currentFloor.ToString())} | SEQUENCE: {stepIndex}/3 {(secretFloorUnlocked ? "(PRESS B9!)" : "")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage55HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.10f, 0.11f, 0.14f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "F3", new Vector2(-210f, -34f), new Vector2(96f, 52f), "FL 3", () => SelectFloor(3));
            MakeBtn(card.transform, "F5", new Vector2(-105f, -34f), new Vector2(96f, 52f), "FL 5", () => SelectFloor(5));
            MakeBtn(card.transform, "F7", new Vector2(0f, -34f), new Vector2(96f, 52f), "FL 7", () => SelectFloor(7));
            MakeBtn(card.transform, "F12", new Vector2(105f, -34f), new Vector2(96f, 52f), "FL 12", () => SelectFloor(12));
            MakeBtn(card.transform, "FB9", new Vector2(210f, -34f), new Vector2(96f, 52f), "B9", () => SelectFloor(-9));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.18f, 0.22f, 0.30f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
