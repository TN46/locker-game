using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public enum ChessPieceKind { Knight, Rook, Bishop }

    /// <summary>
    /// Stage 15 interactive 8x8 Chessboard (A1-H8) with movable White Knight (F6), Rook (A4), Bishop (C5)
    /// and Secret Drawer unlock.
    /// </summary>
    public class Stage15ChessController : InteractiveObject
    {
        [SerializeField] private Transform knightMesh;
        [SerializeField] private Transform rookMesh;
        [SerializeField] private Transform bishopMesh;
        [SerializeField] private Transform boardOrigin;
        [SerializeField] private Transform secretDrawer;
        [SerializeField] private KeyItem drawerGoldenKey;

        private string knightSquare = "B1";
        private string rookSquare = "H1";
        private string bishopSquare = "F1";
        private bool isSolved;

        private GameObject chessModal;
        private ChessPieceKind selectedPiece = ChessPieceKind.Knight;
        private TextMeshProUGUI modalStatusText;
        private readonly Button[,] boardButtons = new Button[8, 8];

        public bool IsSolved => isSolved;
        public string KnightSquare => knightSquare;
        public string RookSquare => rookSquare;
        public string BishopSquare => bishopSquare;

        public override string ActionLabel => isSolved ? "Chessboard (Solved)" : "Play Chess Puzzle";

        public void ConfigureChessPuzzle(Transform origin, Transform knight, Transform rook, Transform bishop,
            Transform drawer, KeyItem keyItem)
        {
            boardOrigin = origin;
            knightMesh = knight;
            rookMesh = rook;
            bishopMesh = bishop;
            secretDrawer = drawer;
            drawerGoldenKey = keyItem;
            objectName = "Wooden Chessboard";
            canInspect = false;
            maxInteractDistance = 3.8f;
            if (drawerGoldenKey != null) drawerGoldenKey.SetRevealed(false);
            SyncPieceWorldPositions();
        }

        public bool MovePiece(ChessPieceKind piece, string square)
        {
            if (isSolved || string.IsNullOrEmpty(square) || square.Length < 2) return false;
            square = square.ToUpperInvariant();
            int col = square[0] - 'A';
            int row = square[1] - '1';
            if (col < 0 || col > 7 || row < 0 || row > 7) return false;

            switch (piece)
            {
                case ChessPieceKind.Knight: knightSquare = square; break;
                case ChessPieceKind.Rook: rookSquare = square; break;
                case ChessPieceKind.Bishop: bishopSquare = square; break;
            }

            AudioManager.Instance?.PlaySfx(SfxType.BookInspect);
            SyncPieceWorldPositions();
            CheckSolution();
            RefreshModal();
            return true;
        }

        private void SyncPieceWorldPositions()
        {
            PlacePieceAtSquare(knightMesh, knightSquare);
            PlacePieceAtSquare(rookMesh, rookSquare);
            PlacePieceAtSquare(bishopMesh, bishopSquare);
        }

        private void PlacePieceAtSquare(Transform mesh, string square)
        {
            if (mesh == null || boardOrigin == null || square.Length < 2) return;
            int col = Mathf.Clamp(square[0] - 'A', 0, 7);
            int row = Mathf.Clamp(square[1] - '1', 0, 7);
            float localX = (col - 3.5f) * 0.11f;
            float localZ = (row - 3.5f) * 0.11f;
            mesh.position = boardOrigin.TransformPoint(new Vector3(localX, 0.072f, localZ));
        }

        private void CheckSolution()
        {
            if (isSolved) return;
            if (knightSquare == "F6" && rookSquare == "A4" && bishopSquare == "C5")
            {
                isSolved = true;
                CloseModal();
                StartCoroutine(OpenSecretDrawerRoutine());
            }
        }

        private IEnumerator OpenSecretDrawerRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.SlideDoor);
            UIManager.Instance?.ShowToast("Checkmate! The secret drawer opened!", false, 3.0f);

            if (secretDrawer != null)
            {
                Vector3 src = secretDrawer.localPosition;
                Vector3 dst = src + new Vector3(0f, 0f, 0.34f);
                float t = 0f;
                while (t < 0.75f)
                {
                    t += Time.deltaTime;
                    secretDrawer.localPosition = Vector3.Lerp(src, dst, Mathf.SmoothStep(0f, 1f, t / 0.75f));
                    yield return null;
                }
            }

            if (drawerGoldenKey != null) drawerGoldenKey.SetRevealed(true);
        }

        public string GetNextChessHint()
        {
            if (knightSquare != "F6") return "Select the White Knight and move it to square F6.";
            if (rookSquare != "A4") return "Knight is on F6! Now move the White Rook to square A4.";
            if (bishopSquare != "C5") return "Now move the White Bishop to square C5.";
            if (!InventoryManager.Instance.HasKey("key_stage15_chess"))
                return "Inspect the opened secret drawer on the side cabinet and collect the Golden Key.";
            return "Use the Golden Key from your Inventory to unlock the locker.";
        }

        public override void Interact(InteractionManager manager)
        {
            if (isSolved)
            {
                UIManager.Instance?.ShowToast("Chess puzzle solved! Collect the key in the secret drawer.", false);
                return;
            }
            OpenModal();
        }

        public void OpenModal()
        {
            EnsureModalBuilt();
            chessModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            RefreshModal();
        }

        public void CloseModal()
        {
            if (chessModal != null) chessModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void RefreshModal()
        {
            if (chessModal == null) return;
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string sq = $"{(char)('A' + c)}{r + 1}";
                    Button b = boardButtons[r, c];
                    if (b == null) continue;
                    var img = b.GetComponent<UnityEngine.UI.Image>();
                    var txt = b.GetComponentInChildren<TextMeshProUGUI>();
                    bool isDark = ((r + c) % 2) == 0;
                    Color baseCol = isDark ? Palette.SlateSurface : new Color(0.84f, 0.79f, 0.68f, 1f);
                    string pieceTag = "";
                    if (knightSquare == sq) { pieceTag = "KN"; baseCol = Palette.BrassAccent; }
                    else if (rookSquare == sq) { pieceTag = "RK"; baseCol = Palette.BrassAccent; }
                    else if (bishopSquare == sq) { pieceTag = "BS"; baseCol = Palette.BrassAccent; }
                    img.color = baseCol;
                    txt.color = string.IsNullOrEmpty(pieceTag) ? (isDark ? Palette.PewterText : Palette.ObsidianBg) : Palette.ObsidianBg;
                    txt.text = string.IsNullOrEmpty(pieceTag) ? sq : $"{pieceTag}\n{sq}";
                }
            }
            if (modalStatusText != null)
            {
                modalStatusText.text = $"Selected Piece: {selectedPiece} | Knight={knightSquare}, Rook={rookSquare}, Bishop={bishopSquare}";
            }
        }

        private void EnsureModalBuilt()
        {
            if (chessModal != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            chessModal = new GameObject("Stage15ChessPanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            chessModal.transform.SetParent(canvas.transform, false);
            var rt = chessModal.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            chessModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(chessModal.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, 700f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            var stGo = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            stGo.transform.SetParent(card.transform, false);
            var stRt = stGo.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0.05f, 0.88f); stRt.anchorMax = new Vector2(0.95f, 0.96f); stRt.offsetMin = Vector2.zero; stRt.offsetMax = Vector2.zero;
            modalStatusText = stGo.GetComponent<TextMeshProUGUI>();
            modalStatusText.fontSize = 20f; modalStatusText.color = Palette.BrassHighlight; modalStatusText.alignment = TextAlignmentOptions.Center;

            // Piece selector row
            CreatePieceBtn(card.transform, "WHITE KNIGHT", new Vector2(-230f, 240f), ChessPieceKind.Knight);
            CreatePieceBtn(card.transform, "WHITE ROOK", new Vector2(0f, 240f), ChessPieceKind.Rook);
            CreatePieceBtn(card.transform, "WHITE BISHOP", new Vector2(230f, 240f), ChessPieceKind.Bishop);

            // 8x8 Grid A1..H8 (Row 8 at top, Row 1 at bottom)
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string sq = $"{(char)('A' + c)}{r + 1}";
                    var sqGo = new GameObject($"Sq_{sq}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
                    sqGo.transform.SetParent(card.transform, false);
                    var sRt = sqGo.GetComponent<RectTransform>();
                    sRt.anchoredPosition = new Vector2((c - 3.5f) * 56f, (r - 3.5f) * 54f - 18f);
                    sRt.sizeDelta = new Vector2(52f, 50f);

                    var lGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
                    lGo.transform.SetParent(sqGo.transform, false);
                    var lRt = lGo.GetComponent<RectTransform>();
                    lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one; lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
                    var tmp = lGo.GetComponent<TextMeshProUGUI>();
                    tmp.fontSize = 13f; tmp.alignment = TextAlignmentOptions.Center;

                    Button b = sqGo.GetComponent<Button>();
                    boardButtons[r, c] = b;
                    string capSq = sq;
                    b.onClick.AddListener(() => MovePiece(selectedPiece, capSq));
                }
            }

            var clGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            clGo.transform.SetParent(card.transform, false);
            clGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -304f);
            clGo.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 50f);
            clGo.GetComponent<UnityEngine.UI.Image>().color = Palette.ObsidianBg;
            var clTxtGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            clTxtGo.transform.SetParent(clGo.transform, false);
            var ctRt = clTxtGo.GetComponent<RectTransform>();
            ctRt.anchorMin = Vector2.zero; ctRt.anchorMax = Vector2.one; ctRt.offsetMin = Vector2.zero; ctRt.offsetMax = Vector2.zero;
            var clTxt = clTxtGo.GetComponent<TextMeshProUGUI>();
            clTxt.text = "CLOSE"; clTxt.fontSize = 20f; clTxt.color = Palette.IvoryText; clTxt.alignment = TextAlignmentOptions.Center;
            clGo.GetComponent<Button>().onClick.AddListener(CloseModal);
        }

        private void CreatePieceBtn(Transform parent, string title, Vector2 pos, ChessPieceKind kind)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().anchoredPosition = pos;
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(210f, 48f);
            go.GetComponent<UnityEngine.UI.Image>().color = Palette.SlateSurface;
            var lGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            lGo.transform.SetParent(go.transform, false);
            var lRt = lGo.GetComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero; lRt.anchorMax = Vector2.one; lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;
            var t = lGo.GetComponent<TextMeshProUGUI>();
            t.text = title; t.fontSize = 17f; t.color = Palette.IvoryText; t.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(() => { selectedPiece = kind; RefreshModal(); });
        }
    }
}
