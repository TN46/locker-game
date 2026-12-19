using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage53ChessmasterController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage53_chess";
        public const int MaxMoves = 3;

        [SerializeField] private Transform rookTransform;
        [SerializeField] private Transform queenTransform;
        [SerializeField] private Transform secretDrawerTransform;
        [SerializeField] private KeyItem rewardKey;

        private int moveCount;
        private int mateStep; // 0 -> need Rook(0) -> 1 -> need Queen(1) -> Checkmate
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int MoveCount => moveCount;
        public int MateStep => mateStep;
        public bool IsSolved => isSolved;

        public void ConfigureChessmaster(Transform rook, Transform queen, Transform drawer, KeyItem keyItem)
        {
            rookTransform = rook;
            queenTransform = queen;
            secretDrawerTransform = drawer;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool PlayPieceMove(int pieceIndex)
        {
            if (isSolved) return true;
            moveCount++;

            if (mateStep == 0 && pieceIndex == 0)
            {
                mateStep = 1;
                if (rookTransform != null) rookTransform.localPosition += new Vector3(0f, 0f, 0.35f);
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                UIManager.Instance?.ShowToast("1. Rh5+ (Check!) — 1 move left for Checkmate!", false, 2.4f);
                RefreshUi();
                return true;
            }

            if (mateStep == 1 && pieceIndex == 1)
            {
                mateStep = 2;
                isSolved = true;
                if (queenTransform != null) queenTransform.localPosition += new Vector3(0.25f, 0f, 0.35f);
                if (secretDrawerTransform != null) secretDrawerTransform.localPosition += new Vector3(0f, 0f, 0.55f);
                if (rewardKey != null) rewardKey.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("2. Qg7# CHECKMATE! Chess Drawer Opened!", false, 3.8f);
                RefreshUi();
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            if (moveCount >= MaxMoves)
            {
                ResetBoard();
                UIManager.Instance?.ShowToast("Move Limit (3) Reached! Board Reset — read the Mate-in-2 note!", true, 2.8f);
            }
            else
            {
                UIManager.Instance?.ShowToast($"Blunder! Black King escaped mate. ({MaxMoves - moveCount} moves left)", true, 2.4f);
            }
            RefreshUi();
            return false;
        }

        public void ResetBoard()
        {
            if (isSolved) return;
            moveCount = 0;
            mateStep = 0;
            RefreshUi();
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Ivory Chess Key from beneath the chess table drawer.";
                return "Use the Ivory Chess Key to unlock the chamber locker.";
            }
            if (level == 1) return "Examine the Grandmaster Scoreboard note for a forced Mate-in-2 using Rook and Queen.";
            if (mateStep == 0)
                return level == 2 ? "Start with a Rook check along the h-file." : "Move White Rook -> H5 first.";
            return level == 2 ? "Deliver checkmate by supporting the Rook with your Queen." : "Move White Queen -> G7# for Checkmate!";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? "CHECKMATE! Drawer Open — Collect Ivory Key!"
                : $"MATE-IN-2 CHALLENGE | Step: {mateStep}/2 | Moves Used: {moveCount}/{MaxMoves}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage53HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.07f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "RookBtn", new Vector2(-175f, -34f), new Vector2(155f, 52f), "ROOK H5", () => PlayPieceMove(0));
            MakeBtn(card.transform, "QueenBtn", new Vector2(0f, -34f), new Vector2(160f, 52f), "QUEEN G7", () => PlayPieceMove(1));
            MakeBtn(card.transform, "ResetBtn", new Vector2(175f, -34f), new Vector2(140f, 52f), "RESET", () => ResetBoard());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.18f, 0.22f, 0.28f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
