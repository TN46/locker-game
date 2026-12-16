using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public enum PanSide { Table, LeftPan, RightPan }

    /// <summary>
    /// Stage 17 weighing balance puzzle with actual per-object weights (2, 3, 4, 5 kg),
    /// dynamic beam tilt animation, and hidden compartment reward.
    /// </summary>
    public class Stage17BalanceController : InteractiveObject
    {
        public static readonly string[] ItemNames = { "Small Iron Block (2 kg)", "Wooden Box (3 kg)", "Stone Block (4 kg)", "Metal Ball (5 kg)" };
        public static readonly int[] ItemWeights = { 2, 3, 4, 5 };

        [SerializeField] private Transform balanceBeam;
        [SerializeField] private Transform[] itemTransforms = new Transform[4];
        [SerializeField] private Vector3[] tableRestPositions = new Vector3[4];
        [SerializeField] private Transform leftPanAnchor;
        [SerializeField] private Transform rightPanAnchor;
        [SerializeField] private Transform compartmentDoor;
        [SerializeField] private KeyItem rewardKey;

        private readonly PanSide[] placements = { PanSide.Table, PanSide.Table, PanSide.Table, PanSide.Table };
        private float currentTiltAngle;
        private bool isSolved;

        private GameObject balanceModal;
        private TextMeshProUGUI statusText;
        private readonly TextMeshProUGUI[] itemSideLabels = new TextMeshProUGUI[4];

        public bool IsSolved => isSolved;
        public int LeftWeight { get; private set; }
        public int RightWeight { get; private set; }
        public override string ActionLabel => isSolved ? "Balance (7 kg = 7 kg)" : "Use Weighing Balance";

        public void ConfigureBalance(Transform beam, Transform[] items, Vector3[] tablePos, Transform leftAnchor,
            Transform rightAnchor, Transform compDoor, KeyItem keyItem)
        {
            balanceBeam = beam;
            itemTransforms = items;
            tableRestPositions = tablePos;
            leftPanAnchor = leftAnchor;
            rightPanAnchor = rightAnchor;
            compartmentDoor = compDoor;
            rewardKey = keyItem;
            objectName = "Weighing Balance";
            canInspect = false;
            maxInteractDistance = 3.8f;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Update()
        {
            if (balanceBeam == null) return;
            int diff = LeftWeight - RightWeight; // positive = left heavier -> tilt +Z down on left
            float targetAngle = Mathf.Clamp(diff * 4.5f, -22f, 22f);
            currentTiltAngle = Mathf.Lerp(currentTiltAngle, targetAngle, Time.deltaTime * 6f);
            balanceBeam.localRotation = Quaternion.Euler(0f, 0f, currentTiltAngle);
        }

        public void SetItemPlacement(int itemIndex, PanSide side)
        {
            if (isSolved || itemIndex < 0 || itemIndex >= 4) return;
            placements[itemIndex] = side;
            AudioManager.Instance?.PlaySfx(SfxType.BookInspect);
            RecalculateWeightsAndVisuals();
            RefreshModal();
        }

        public void CycleItemPlacement(int itemIndex)
        {
            if (itemIndex < 0 || itemIndex >= 4) return;
            PanSide next = (PanSide)(((int)placements[itemIndex] + 1) % 3);
            SetItemPlacement(itemIndex, next);
        }

        private void RecalculateWeightsAndVisuals()
        {
            int lw = 0, rw = 0, lCount = 0, rCount = 0;
            for (int i = 0; i < 4; i++)
            {
                if (placements[i] == PanSide.LeftPan)
                {
                    lw += ItemWeights[i];
                    PlaceTransform(i, leftPanAnchor, lCount++);
                }
                else if (placements[i] == PanSide.RightPan)
                {
                    rw += ItemWeights[i];
                    PlaceTransform(i, rightPanAnchor, rCount++);
                }
                else if (itemTransforms[i] != null && tableRestPositions != null && i < tableRestPositions.Length)
                {
                    itemTransforms[i].SetParent(null, true);
                    itemTransforms[i].position = tableRestPositions[i];
                }
            }

            LeftWeight = lw;
            RightWeight = rw;

            // Validate BOTH actual equal weight (7kg == 7kg) AND the required 2-vs-2 sides ({2+5} vs {3+4})
            bool validStrictSides = placements[0] == PanSide.LeftPan && placements[3] == PanSide.LeftPan &&
                                    placements[1] == PanSide.RightPan && placements[2] == PanSide.RightPan;

            if (!isSolved && LeftWeight == 7 && RightWeight == 7 && lCount == 2 && rCount == 2 && validStrictSides)
            {
                isSolved = true;
                CloseModal();
                StartCoroutine(RevealCompartmentRoutine());
            }
        }

        private void PlaceTransform(int idx, Transform pan, int slotOffset)
        {
            if (itemTransforms[idx] == null || pan == null) return;
            itemTransforms[idx].SetParent(pan, true);
            itemTransforms[idx].localPosition = new Vector3((slotOffset - 0.5f) * 0.16f, 0.04f, 0f);
        }

        private IEnumerator RevealCompartmentRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Balance level at 7 kg = 7 kg! Secret compartment opened!", false, 3.5f);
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

        public string GetNextBalanceHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey("key_stage17_balance"))
                    return "Collect the Golden Key from the opened mechanical compartment.";
                return "Insert the Golden Key into the locker keyhole.";
            }
            if (LeftWeight == 0 && RightWeight == 0)
                return "Inspect the 4 weighted objects first: Iron Block (2kg), Wooden Box (3kg), Stone Block (4kg), Metal Ball (5kg).";

            bool leftCorrect = placements[0] == PanSide.LeftPan && placements[3] == PanSide.LeftPan && placements[1] != PanSide.LeftPan && placements[2] != PanSide.LeftPan;
            if (!leftCorrect)
                return "Place Small Iron Block (2 kg) + Metal Ball (5 kg) on the LEFT pan (7 kg total).";

            return "Left pan is 7 kg! Now place Wooden Box (3 kg) + Stone Block (4 kg) on the RIGHT pan.";
        }

        public override void Interact(InteractionManager manager)
        {
            if (isSolved)
            {
                UIManager.Instance?.ShowToast("Balance solved! Collect the key in the compartment.", false);
                return;
            }
            OpenModal();
        }

        public void OpenModal()
        {
            EnsureModal();
            balanceModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            RefreshModal();
        }

        public void CloseModal()
        {
            if (balanceModal != null) balanceModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void RefreshModal()
        {
            if (balanceModal == null) return;
            if (statusText != null)
            {
                string tiltMsg = LeftWeight == RightWeight ? (LeftWeight == 7 ? "BALANCED (7 = 7 kg)" : "EQUAL (NEED 7 KG)") : (LeftWeight > RightWeight ? "LEFT IS HEAVIER" : "RIGHT IS HEAVIER");
                statusText.text = $"LEFT PAN: {LeftWeight} kg   |   {tiltMsg}   |   RIGHT PAN: {RightWeight} kg";
            }
            for (int i = 0; i < 4; i++)
            {
                if (itemSideLabels[i] == null) continue;
                string sideStr = placements[i] == PanSide.LeftPan ? "LEFT PAN" : (placements[i] == PanSide.RightPan ? "RIGHT PAN" : "ON TABLE");
                itemSideLabels[i].text = $"{ItemNames[i]}\n[{sideStr}]";
            }
        }

        private void EnsureModal()
        {
            if (balanceModal != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            balanceModal = new GameObject("Stage17BalancePanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            balanceModal.transform.SetParent(canvas.transform, false);
            var rt = balanceModal.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            balanceModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(balanceModal.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(860f, 520f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            statusText = MakeLabel(card.transform, "LEFT: 0 kg | RIGHT: 0 kg", 22f, Palette.BrassHighlight, new Vector2(0.05f, 0.80f), new Vector2(0.95f, 0.94f));

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                float y = 105f - i * 76f;
                itemSideLabels[i] = MakeLabel(card.transform, ItemNames[i], 19f, Palette.IvoryText, Vector2.zero, Vector2.zero);
                itemSideLabels[i].rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                itemSideLabels[i].rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                itemSideLabels[i].rectTransform.anchoredPosition = new Vector2(-210f, y);
                itemSideLabels[i].rectTransform.sizeDelta = new Vector2(360f, 60f);

                MakeBtn(card.transform, "LEFT", new Vector2(45f, y), new Vector2(115f, 54f), Palette.SlateSurface, () => SetItemPlacement(idx, PanSide.LeftPan));
                MakeBtn(card.transform, "TABLE", new Vector2(175f, y), new Vector2(115f, 54f), Palette.ObsidianBg, () => SetItemPlacement(idx, PanSide.Table));
                MakeBtn(card.transform, "RIGHT", new Vector2(305f, y), new Vector2(115f, 54f), Palette.SlateSurface, () => SetItemPlacement(idx, PanSide.RightPan));
            }

            MakeBtn(card.transform, "CLOSE", new Vector2(0f, -206f), new Vector2(220f, 52f), Palette.BrassAccent, CloseModal);
        }

        private static TextMeshProUGUI MakeLabel(Transform p, string t, float sz, Color c, Vector2 aMin, Vector2 aMax)
        {
            var go = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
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
            MakeLabel(go.transform, txt, 18f, Palette.IvoryText, Vector2.zero, Vector2.one);
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
