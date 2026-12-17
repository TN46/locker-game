using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage39MultiRoomController : MonoBehaviour
    {
        public static readonly string[] Room1Order = { "Star", "Sun", "Moon", "Key" };
        public const string FinalRoom3Code = "3974";

        [SerializeField] private Transform doorRoom1To2;
        [SerializeField] private Transform doorRoom2To3;
        [SerializeField] private Stage39RoomInteractable[] room2Mirrors = new Stage39RoomInteractable[2];
        [SerializeField] private PasswordLockController room3Keypad;
        [SerializeField] private LockerController finalLocker;

        private int room1Step;
        private bool room1Solved;
        private bool room2Solved;
        private bool room3Solved;
        private TextMeshProUGUI hudTxt;

        public bool Room1Solved => room1Solved;
        public bool Room2Solved => room2Solved;
        public bool Room3Solved => room3Solved;

        public void ConfigureMultiRoom(Transform door1, Transform door2, Stage39RoomInteractable[] mirrors, PasswordLockController keypad, LockerController locker)
        {
            doorRoom1To2 = door1;
            doorRoom2To3 = door2;
            room2Mirrors = mirrors;
            room3Keypad = keypad;
            finalLocker = locker;
            if (finalLocker != null) finalLocker.ConfigureExternalLock("Solve Room 1, Room 2, and Room 3 Password to unlock the Master Locker.");
            if (room3Keypad != null) room3Keypad.SetKeypadEnabled(false);
        }

        private void Start()
        {
            if (room3Keypad != null) room3Keypad.OnPasswordUnlocked += HandleRoom3CodeUnlocked;
            EnsureHud();
            RefreshUi("Room 1: Press Symbols (Star -> Sun -> Moon -> Key)");
        }

        private void OnDestroy()
        {
            if (room3Keypad != null) room3Keypad.OnPasswordUnlocked -= HandleRoom3CodeUnlocked;
        }

        public void OnSymbolPressed(Stage39RoomInteractable sym)
        {
            if (room1Solved || sym == null) return;
            if (sym.SymbolName == Room1Order[room1Step])
            {
                room1Step++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (room1Step >= Room1Order.Length)
                {
                    room1Solved = true;
                    StageObjectiveHUD.Instance?.SetStepCompleted(0);
                    if (doorRoom1To2 != null) doorRoom1To2.localPosition += new Vector3(2.1f, 0f, 0f);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Room 1 Solved! Code Part A: '39' — Enter Room 2!", false, 3.6f);
                    RefreshUi("Room 2 Open! Clue A = 39. Align Laser Mirrors.");
                }
                else
                {
                    RefreshUi($"Room 1 Symbol {room1Step}/4 OK");
                }
            }
            else
            {
                room1Step = 0;
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Wrong Symbol Sequence! Reset Room 1.", true, 2.2f);
                RefreshUi("Room 1 Reset (0/4)");
            }
        }

        public void OnMirrorInteracted(Stage39RoomInteractable m)
        {
            if (!room1Solved) { UIManager.Instance?.ShowToast("Complete Room 1 first!", true); return; }
            if (room2Solved || m == null) return;
            m.RotateMirrorStep();
            AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            CheckMirrorsSolved();
        }

        public void SolveRoom2MirrorsForTest()
        {
            if (!room1Solved || room2Mirrors == null) return;
            if (room2Mirrors.Length >= 2)
            {
                if (room2Mirrors[0] != null) room2Mirrors[0].SetMirrorDirect(90);
                if (room2Mirrors[1] != null) room2Mirrors[1].SetMirrorDirect(180);
            }
            CheckMirrorsSolved();
        }

        private void CheckMirrorsSolved()
        {
            if (room2Solved || room2Mirrors == null) return;
            for (int i = 0; i < room2Mirrors.Length; i++)
                if (room2Mirrors[i] != null && !room2Mirrors[i].IsMirrorAligned) { RefreshUi("Room 2: Keep rotating mirrors..."); return; }

            room2Solved = true;
            StageObjectiveHUD.Instance?.SetStepCompleted(1);
            if (doorRoom2To3 != null) doorRoom2To3.localPosition += new Vector3(2.1f, 0f, 0f);
            if (room3Keypad != null) room3Keypad.SetKeypadEnabled(true);
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Room 2 Laser Connected! Code Part B: '74' — Enter Room 3!", false, 3.8f);
            RefreshUi("Room 3 Open! Combine Clue A (39) + Clue B (74) -> 3974");
        }

        private void HandleRoom3CodeUnlocked()
        {
            if (room3Solved) return;
            room3Solved = true;
            StageObjectiveHUD.Instance?.SetStepCompleted(2);
            if (finalLocker != null) finalLocker.SetExternalMechanismSolved(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("All 3 Connected Rooms Cleared! Open Final Locker!", false, 3.5f);
            RefreshUi("ROOM 3 UNLOCKED — Open Master Locker!");
        }

        public string GetNextMultiRoomHint()
        {
            if (!room1Solved)
                return $"Room 1: Press the {Room1Order[Mathf.Clamp(room1Step, 0, Room1Order.Length - 1)]} stone next.";
            if (!room2Solved)
                return "Room 2: Rotate Relay Mirror 1 to 90° and Mirror 2 to 180° to hit the receiver.";
            if (!room3Solved)
                return $"Room 3: Combine Room 1 (39) + Room 2 (74) -> Enter password {FinalRoom3Code}.";
            return "Interact with the Master Locker to complete Stage 39!";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null)
                hudTxt.text = $"ROOMS CLEARED: {(room1Solved ? 1 : 0) + (room2Solved ? 1 : 0) + (room3Solved ? 1 : 0)}/3\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("MultiRoomCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(460f, 64f);
            card.GetComponent<UnityEngine.UI.Image>().color = new Color(0.06f, 0.08f, 0.14f, 0.88f);
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14f; hudTxt.color = Palette.GoldAccent; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
