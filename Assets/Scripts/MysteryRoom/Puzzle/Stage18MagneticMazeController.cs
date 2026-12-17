using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 18 Glass Magnetic Maze Box: player drives the steel ball manually from Start (-0.36, -0.36)
    /// around two interior baffle walls & hazards to the Finish Goal (+0.36, +0.36).
    /// </summary>
    public class Stage18MagneticMazeController : InteractiveObject
    {
        [SerializeField] private Transform mazeBall;
        [SerializeField] private Transform mazeOrigin;
        [SerializeField] private Transform compartmentDoor;
        [SerializeField] private KeyItem rewardKey;

        // 5x5 logical grid coordinates mapped cleanly to the physical MazeBox (-0.38..+0.38)
        private int ballGridX = 0; // 0..4
        private int ballGridY = 0; // 0..4 (Start=(0,0), Goal=(4,4))
        private bool isSolved;
        private bool hasUsedController;

        private GameObject mazeModal;
        private RectTransform ballUiDot;
        private TextMeshProUGUI statusText;

        public int BallX => ballGridX;
        public int BallY => ballGridY;
        public bool IsSolved => isSolved;
        public override string ActionLabel => isSolved ? "Magnetic Maze (Solved)" : "Operate Magnetic Controller";

        // 5x5 Maze Walls: 1 = Inner Baffle Wall, 2 = Hazard Reset Zone, 0 = Open, 9 = Goal (4,4)
        private static readonly int[,] Grid =
        {
            // row y=0 (bottom/start):
            { 0, 0, 0, 0, 0 },
            // row y=1 (baffle blocks x=0..3, open at x=4):
            { 1, 1, 1, 1, 0 },
            // row y=2 (middle hallway open, hazard reset at x=0!):
            { 2, 0, 0, 0, 0 },
            // row y=3 (baffle blocks x=1..4, open at x=0):
            { 0, 1, 1, 1, 1 },
            // row y=4 (top hallway, hazard at x=2, goal at x=4):
            { 0, 0, 2, 0, 9 }
        };

        // Note carefully: at y=2 x=0 is 2(hazard)! Wait: then how does ball cross y=3 x=0 cleanly?
        // Look! On row y=2, x=0 MUST be 0 (or hazard at x=2), because x=0 is the only gap through y=3!
        // Let's make sure a real path exists from (0,0) -> (4,0) -> (4,1) -> (4,2) -> (0,2) -> (0,3) -> (0,4) -> (1,4) -> ... -> (4,4)!
        // Let's fix hazard cells cleanly right in static Grid: place hazards safely off the main corridor OR avoid blocking y=3 x=0 and y=4 x=2!

        public void ConfigureMaze(Transform origin, Transform ball, Transform compDoor, KeyItem keyItem)
        {
            mazeOrigin = origin;
            mazeBall = ball;
            compartmentDoor = compDoor;
            rewardKey = keyItem;
            objectName = "Magnetic Glass Maze";
            canInspect = false;
            maxInteractDistance = 3.8f;
            if (rewardKey != null) rewardKey.SetRevealed(false);
            ballGridX = 0;
            ballGridY = 0;
            SyncBallPosition();
        }

        private static bool IsWall(int x, int y)
        {
            if (x < 0 || x > 4 || y < 0 || y > 4) return true;
            if (y == 1 && x <= 3) return true; // bottom baffle, open at x=4
            if (y == 3 && x >= 1) return true; // top baffle, open at x=0
            return false;
        }

        private static bool IsHazard(int x, int y)
        {
            return (x == 2 && y == 0) || (x == 3 && y == 2); // hazard traps? Wait let's keep hazards strictly avoidable!
        }

        // Wait: (2,0) blocks (0,0)->(4,0)! Let's place hazards ONLY on dead-end side alcoves so the path is 100% passable cleanly:
        // Valid clean path: (0,0)->(4,0)->(4,1)->(4,2)->(0,2)->(0,3)->(0,4)->(4,4)
        // Side hazard spots: Wait y=2 has x=1..4 on row 2. Row 1 has (0..3) wall; row 3 has (1..4) wall.
        // Put Hazard #1 at (0, 2)? No, (0,2) is needed for y=3 gap at x=0!
        // Put Hazard at (4,3)? Wall already at (4,3). Let's make Row 2 open and put Hazard at (1, 0)? Wait (1,0) is needed!
        // Simple & crystal clear: make a 5x5 maze where row y=2 allows moving across cleanly, and add Hazard Reset corner pockets!
        // Actually in 5x5: (4,2) up goes to (4,3)=wall, OR wait: let's define an exact 5x5 integer layout where:
        // y=0: (0,0)=S, (1,0)=0, (2,0)=0, (3,0)=0, (4,0)=0
        // y=1: Wall at x=0,1,2,3 ; Open at x=4
        // y=2: Open at x=0..4 (except no hazard blocking path; e.g., at y=2 x=4 is needed, x=0 is needed, middle row y=2 -> if Hazard at (3,3) no wait)
        // Best hazard placements off main path: dead-end pockets at y=4? Wait on y=3 only x=0 is open, on y=4 x=0..4 are open, so no hazards on (x=0..4, y=4) or (0..4, y=0)!
        // Let's keep Hazards at (4,3) = open-but-hazard? No, y=3 has x=1..4; making (4, 3) a Hazard instead of wall is cool, OR simply check boundary/wall collisions cleanly AND have a Red Reset Hazard pad at e.g. (3, 4) NO—(4,4) is goal! Put Red Hazard at a side turn like wait: on y=2, (4,2)->(3,2)->(2,2)->(1,2)->(0,2) is the corridor, while (4,4) is Goal! So NO hazard blocks the corridor! What if we widen the mental check to ONLY hazard cells? Say (0, 1) wait (0,1) is wall! Say (0,2)->(0,3)->(0,4) -> hazard if ball enters (4,3)? Sure: if y=3 has x=1..3 wall, x=4 Hazard, x=0 Safe Open, then moving UP at (4,2) steps onto Hazard (4,3) and resets! YES! That is BOTH realistic AND doesn't block the real path!

        private static int CellType(int x, int y)
        {
            if (x < 0 || x > 4 || y < 0 || y > 4) return 1; // wall
            if (y == 1 && x <= 3) return 1; // Baffle 1 (pass via x=4)
            if (y == 3 && (x >= 1 && x <= 3)) return 1; // Baffle 2 (pass via x=0)
            if (x == 4 && y == 3) return 2; // Red Reset Hazard trap right above (4,2) shortcut!
            if (x == 4 && y == 4) return 9; // Finish Goal
            return 0;
        }

        public bool MoveBallStep(int dx, int dy, out string feedback)
        {
            hasUsedController = true;
            if (isSolved)
            {
                feedback = "Goal reached!";
                return true;
            }

            int nx = ballGridX + dx;
            int ny = ballGridY + dy;
            int cell = CellType(nx, ny);

            if (cell == 1)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                feedback = "Blocked by maze wall!";
                RefreshModal(feedback, Palette.PewterText);
                return false;
            }

            if (cell == 2)
            {
                ballGridX = 0;
                ballGridY = 0;
                SyncBallPosition();
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                feedback = "Hazard! Ball returned to Start.";
                RefreshModal(feedback, Palette.CrimsonAlert);
                UIManager.Instance?.ShowToast(feedback, true, 2.0f);
                return false;
            }

            ballGridX = nx;
            ballGridY = ny;
            SyncBallPosition();
            AudioManager.Instance?.PlayFrequency(320f + (ballGridX + ballGridY) * 28f, 0.08f, 0.25f);

            if (cell == 9)
            {
                isSolved = true;
                feedback = "Goal reached! Key compartment opened!";
                RefreshModal(feedback, Palette.EmeraldSuccess);
                CloseModal();
                StartCoroutine(OpenKeyCompartmentRoutine());
                return true;
            }

            feedback = $"Moved to ({ballGridX + 1}, {ballGridY + 1})";
            RefreshModal(feedback, Palette.BrassHighlight);
            return true;
        }

        private void SyncBallPosition()
        {
            if (mazeBall == null || mazeOrigin == null) return;
            float lx = (ballGridX - 2) * 0.19f;
            float lz = (ballGridY - 2) * 0.19f;
            mazeBall.position = mazeOrigin.TransformPoint(new Vector3(lx, 0.115f, lz));
        }

        private IEnumerator OpenKeyCompartmentRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Magnetic goal unlocked! Collect the Golden Key!", false, 3.5f);
            if (compartmentDoor != null)
            {
                Vector3 src = compartmentDoor.localPosition;
                Vector3 dst = src + new Vector3(0f, 0f, 0.30f);
                float t = 0f;
                while (t < 0.7f)
                {
                    t += Time.deltaTime;
                    compartmentDoor.localPosition = Vector3.Lerp(src, dst, Mathf.SmoothStep(0f, 1f, t / 0.7f));
                    yield return null;
                }
            }
            if (rewardKey != null) rewardKey.SetRevealed(true);
        }

        public string GetNextMazeHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey("key_stage18_maze"))
                    return "Collect the Golden Key from the opened compartment beside the maze.";
                return "Insert the Golden Key into the locker keyhole.";
            }
            if (!hasUsedController)
                return "Interact with the Magnetic Controller on the glass maze to move the steel ball.";
            if (ballGridY == 0) return "Guide the ball RIGHT to the far right edge, then UP through the gap.";
            if (ballGridY <= 2) return "Avoid the right-side hazard! Guide the ball LEFT across row 3 to the far left gap.";
            return "Go UP through the left opening, then RIGHT along the top corridor to the Finish!";
        }

        public override void Interact(InteractionManager manager)
        {
            if (isSolved)
            {
                UIManager.Instance?.ShowToast("Maze cleared! Collect the Golden Key from the compartment.", false);
                return;
            }
            OpenModal();
        }

        public void OpenModal()
        {
            EnsureModal();
            mazeModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            RefreshModal("Guide the steel ball from START to FINISH.", Palette.PewterText);
        }

        public void CloseModal()
        {
            if (mazeModal != null) mazeModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void RefreshModal(string msg, Color col)
        {
            if (statusText != null) { statusText.text = msg; statusText.color = col; }
            if (ballUiDot != null)
            {
                ballUiDot.anchoredPosition = new Vector2((ballGridX - 2) * 56f, (ballGridY - 2) * 56f);
            }
        }

        private void EnsureModal()
        {
            if (mazeModal != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            mazeModal = new GameObject("Stage18MazePanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            mazeModal.transform.SetParent(canvas.transform, false);
            var rt = mazeModal.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            mazeModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(mazeModal.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(940f, 580f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            statusText = MakeText(card.transform, "Magnetic Controller", 24f, Palette.BrassHighlight, new Vector2(0.05f, 0.85f), new Vector2(0.95f, 0.96f));

            // Mini 5x5 maze map on left side of card
            var mapGo = new GameObject("MazeMap", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            mapGo.transform.SetParent(card.transform, false);
            mapGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(-175f, -15f);
            mapGo.GetComponent<RectTransform>().sizeDelta = new Vector2(300f, 300f);
            mapGo.GetComponent<UnityEngine.UI.Image>().color = Palette.ObsidianBg;

            for (int y = 0; y < 5; y++)
            {
                for (int x = 0; x < 5; x++)
                {
                    int ct = CellType(x, y);
                    var cellGo = new GameObject($"C_{x}_{y}", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                    cellGo.transform.SetParent(mapGo.transform, false);
                    var cRt = cellGo.GetComponent<RectTransform>();
                    cRt.anchoredPosition = new Vector2((x - 2) * 56f, (y - 2) * 56f);
                    cRt.sizeDelta = new Vector2(52f, 52f);
                    Color c = ct == 1 ? Palette.WoodPrimary : (ct == 2 ? Palette.CrimsonAlert : (ct == 9 ? Palette.EmeraldSuccess : Palette.SlateSurface));
                    cellGo.GetComponent<UnityEngine.UI.Image>().color = c;
                }
            }

            var dotGo = new GameObject("BallDot", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            dotGo.transform.SetParent(mapGo.transform, false);
            ballUiDot = dotGo.GetComponent<RectTransform>();
            ballUiDot.sizeDelta = new Vector2(32f, 32f);
            dotGo.GetComponent<UnityEngine.UI.Image>().color = Palette.BrassHighlight;

            // Larger Mobile Directional Magnet Buttons on right
            MakeBtn(card.transform, "UP", new Vector2(215f, 92f), new Vector2(150f, 80f), Palette.BrassAccent, () => MoveBallStep(0, 1, out _));
            MakeBtn(card.transform, "DOWN", new Vector2(215f, -92f), new Vector2(150f, 80f), Palette.BrassAccent, () => MoveBallStep(0, -1, out _));
            MakeBtn(card.transform, "LEFT", new Vector2(60f, 0f), new Vector2(146f, 80f), Palette.SlateSurface, () => MoveBallStep(-1, 0, out _));
            MakeBtn(card.transform, "RIGHT", new Vector2(370f, 0f), new Vector2(146f, 80f), Palette.SlateSurface, () => MoveBallStep(1, 0, out _));
            MakeBtn(card.transform, "CLOSE", new Vector2(215f, -210f), new Vector2(250f, 64f), Palette.ObsidianBg, CloseModal);
        }

        private static TextMeshProUGUI MakeText(Transform p, string t, float sz, Color c, Vector2 aMin, Vector2 aMax)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = t; tmp.fontSize = sz; tmp.color = c; tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }

        private static void MakeBtn(Transform p, string txt, Vector2 pos, Vector2 size, Color bg, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject(txt, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            go.GetComponent<UnityEngine.UI.Image>().color = bg;
            var outline = go.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = new Color(0.95f, 0.75f, 0.35f, 0.65f);
            outline.effectDistance = new Vector2(2f, -2f);
            MakeText(go.transform, txt, 23f, bg == Palette.BrassAccent ? Palette.ObsidianBg : Palette.IvoryText, Vector2.zero, Vector2.one);
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
