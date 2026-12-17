using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage33CraneController : MonoBehaviour
    {
        public const string KeyId = "key_stage33_warehouse";

        [SerializeField] private Transform craneTrolley;
        [SerializeField] private Transform[] crates = new Transform[3]; // 0=Large, 1=Medium, 2=Small
        [SerializeField] private Vector3[] targetSlots = new Vector3[3];
        [SerializeField] private KeyItem rewardKey;

        private int heldCrate = -1;
        private bool[] placedCorrect = new bool[3];
        private int placedCount;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int HeldCrate => heldCrate;
        public int PlacedCount => placedCount;
        public bool IsSolved => isSolved;

        public void ConfigureCrane(Transform trolley, Transform[] crateArr, Vector3[] slotPositions, KeyItem keyItem)
        {
            craneTrolley = trolley;
            crates = crateArr;
            targetSlots = slotPositions;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Move Crane & Magnet-Stack 3 Crates onto Target Pads.");
        }

        public void MoveCrane(float dx, float dz)
        {
            if (craneTrolley == null) return;
            Vector3 p = craneTrolley.localPosition;
            p.x = Mathf.Clamp(p.x + dx, -4.0f, 4.0f);
            p.z = Mathf.Clamp(p.z + dz, -3.5f, 3.5f);
            craneTrolley.localPosition = p;
            if (heldCrate >= 0 && heldCrate < crates.Length && crates[heldCrate] != null)
            {
                crates[heldCrate].position = new Vector3(craneTrolley.position.x, 2.2f, craneTrolley.position.z);
            }
            AudioManager.Instance?.PlaySfx(SfxType.CraneMove);
            RefreshUi($"Crane X:{p.x:F1} Z:{p.z:F1} | Placed {placedCount}/3");
        }

        public void ToggleMagnet()
        {
            if (craneTrolley == null || isSolved) return;

            if (heldCrate < 0)
            {
                int best = -1;
                float bestDist = 2.4f;
                for (int i = 0; i < crates.Length; i++)
                {
                    if (crates[i] == null || placedCorrect[i]) continue;
                    Vector2 cPos = new Vector2(crates[i].position.x, crates[i].position.z);
                    Vector2 tPos = new Vector2(craneTrolley.position.x, craneTrolley.position.z);
                    float d = Vector2.Distance(cPos, tPos);
                    if (d < bestDist) { bestDist = d; best = i; }
                }
                if (best >= 0)
                {
                    heldCrate = best;
                    crates[heldCrate].position = new Vector3(craneTrolley.position.x, 2.2f, craneTrolley.position.z);
                    AudioManager.Instance?.PlaySfx(SfxType.KeyPickup);
                    RefreshUi($"Magnet Locked Crate #{heldCrate + 1}!");
                }
                else
                {
                    UIManager.Instance?.ShowToast("Move crane above an unplaced crate to pick it up.", true, 2.0f);
                }
            }
            else
            {
                // Enforce base-first stacking order: must place crate 0 -> 1 -> 2 in sequence
                int targetIdx = heldCrate;
                if (targetIdx > 0 && !placedCorrect[targetIdx - 1])
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast($"Place Larger Crate #{targetIdx} at the base first!", true, 2.4f);
                    return;
                }

                Vector2 tPos = new Vector2(craneTrolley.position.x, craneTrolley.position.z);
                Vector2 sPos = new Vector2(targetSlots[targetIdx].x, targetSlots[targetIdx].z);
                if (Vector2.Distance(tPos, sPos) < 2.1f)
                {
                    crates[targetIdx].position = targetSlots[targetIdx];
                    placedCorrect[targetIdx] = true;
                    placedCount++;
                    heldCrate = -1;
                    StageObjectiveHUD.Instance?.SetStepCompleted(Mathf.Clamp(placedCount - 1, 0, 2));
                    AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                    if (placedCount >= 3)
                    {
                        isSolved = true;
                        if (rewardKey != null) rewardKey.SetRevealed(true);
                        AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                        UIManager.Instance?.ShowToast("Crane Platform Complete! High Key lowered & ready!", false, 3.2f);
                    }
                    RefreshUi(isSolved ? "PLATFORM READY! Collect Warehouse Key." : $"Crate #{targetIdx + 1} Stacked ({placedCount}/3)!");
                }
                else
                {
                    crates[targetIdx].position = new Vector3(craneTrolley.position.x, 0.45f, craneTrolley.position.z);
                    heldCrate = -1;
                    AudioManager.Instance?.PlaySfx(SfxType.UiClick);
                    RefreshUi($"Dropped Crate #{targetIdx + 1}. Align over Yellow Pad.");
                }
            }
        }

        public void SolveCraneStepForTest(int crateIdx)
        {
            if (crateIdx < 0 || crateIdx >= crates.Length || placedCorrect[crateIdx]) return;
            crates[crateIdx].position = targetSlots[crateIdx];
            placedCorrect[crateIdx] = true;
            placedCount++;
            heldCrate = -1;
            StageObjectiveHUD.Instance?.SetStepCompleted(Mathf.Clamp(placedCount - 1, 0, 2));
            if (placedCount >= 3)
            {
                isSolved = true;
                if (rewardKey != null) rewardKey.SetRevealed(true);
            }
            RefreshUi(isSolved ? "PLATFORM READY!" : $"Stacked {placedCount}/3");
        }

        public string GetNextCraneHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Collect the Golden Warehouse Key unlocked by the crate platform.";
                return "Insert the Warehouse Key into the locker keyhole.";
            }
            for (int i = 0; i < 3; i++)
                if (!placedCorrect[i]) return $"Use Crane Magnet to pick up Crate #{i + 1} and drop it on Platform Zone #{i + 1}.";
            return "Complete the 3-crate platform.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"MAGNETIC CRANE ({placedCount}/3)\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("CraneHudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -110f); rt.sizeDelta = new Vector2(760f, 148f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.04f, 0.92f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.65f);

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0, 0.56f); tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 19f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.GoldAccent; hudTxt.alignment = TextAlignmentOptions.Center;

            CreateBtn(card.transform, "LEFT", new Vector2(-288f, -30f), () => MoveCrane(-0.9f, 0f));
            CreateBtn(card.transform, "RIGHT", new Vector2(-144f, -30f), () => MoveCrane(0.9f, 0f));
            CreateBtn(card.transform, "UP", new Vector2(0f, -30f), () => MoveCrane(0f, 0.9f));
            CreateBtn(card.transform, "DOWN", new Vector2(144f, -30f), () => MoveCrane(0f, -0.9f));
            CreateBtn(card.transform, "MAGNET", new Vector2(288f, -30f), ToggleMagnet);
        }

        private void CreateBtn(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject("B_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(134f, 66f);
            go.GetComponent<Image>().color = label == "MAGNET" ? new Color(0.65f, 0.42f, 0.12f, 1f) : new Color(0.20f, 0.24f, 0.30f, 1f);
            go.AddComponent<Outline>().effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.65f);
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var txt = tGo.GetComponent<TextMeshProUGUI>(); txt.text = label; txt.fontSize = 20f; txt.fontStyle = FontStyles.Bold; txt.color = Palette.IvoryText; txt.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
