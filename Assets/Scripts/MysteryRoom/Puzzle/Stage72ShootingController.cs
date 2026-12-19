using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage72ShootingController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage72_k1";
        public const string Key2Id = "key_stage72_k2";
        private static readonly int[] TargetOrder = { 4, 7, 9 };

        [SerializeField] private Transform[] movingTargets = new Transform[3];
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;

        private int hitStep;
        private bool rangeSolved;
        private bool boxClueFound;
        private bool searchSolved;
        private float railTimer;
        private TextMeshProUGUI hudTxt;

        public bool RangeSolved => rangeSolved;
        public bool SearchSolved => searchSolved;

        public void ConfigureRange(Transform[] targets, KeyItem k1, KeyItem k2)
        {
            movingTargets = targets;
            key1Item = k1;
            key2Item = k2;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(72))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(72, "range")) { rangeSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(72, "search")) { searchSolved = true; key2Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        private void Update()
        {
            if (movingTargets == null) return;
            railTimer += Time.deltaTime;
            for (int i = 0; i < movingTargets.Length; i++)
            {
                if (movingTargets[i] == null) continue;
                Vector3 p = movingTargets[i].localPosition;
                float baseX = -1.2f + i * 1.2f;
                p.x = baseX + Mathf.Sin(railTimer * (1.2f + i * 0.35f) + i) * 0.36f;
                movingTargets[i].localPosition = p;
            }
        }

        public void InspectControlPanel()
        {
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowToast("Range Console: Shoot moving targets strictly Low -> High: 4 -> 7 -> 9!", false, 3.6f);
        }

        public bool ShootTarget(int targetNumber)
        {
            if (rangeSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.Gunshot);
            if (targetNumber == TargetOrder[hitStep])
            {
                hitStep++;
                if (hitStep >= 3)
                {
                    rangeSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(72, "range");
                    if (key1Item != null) key1Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Bullseye Sequence (4-7-9)! Console Drawer Opened -> Key #1!", false, 3.8f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Direct Hit on Target #{targetNumber}! ({hitStep}/3)", false, 2.0f);
                }
                RefreshUi();
                return true;
            }

            hitStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast($"Wrong Target ({targetNumber})! Rail sequence reset (Shoot 4 -> 7 -> 9).", true, 2.4f);
            RefreshUi();
            return false;
        }

        public bool SearchStorage(int storageIdx)
        {
            if (searchSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (storageIdx == 1)
            {
                boxClueFound = true;
                UIManager.Instance?.ShowToast("Cardboard Box #2 Note: 'Spare Steel Key moved inside Metal Equipment Cabinet!'", false, 3.2f);
                RefreshUi();
                return true;
            }
            if (storageIdx == 3)
            {
                if (!boxClueFound)
                {
                    UIManager.Instance?.ShowToast("Cabinet Locked! Search Cardboard Box #2 for the cabinet combination tag first.", true, 2.6f);
                    return false;
                }
                searchSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(72, "search");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Equipment Cabinet Unlocked! Key #2 Found Inside!", false, 3.6f);
                RefreshUi();
                return true;
            }
            UIManager.Instance?.ShowToast($"Storage #{storageIdx + 1}: Empty brass casings and ear protection.", false, 2.0f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!rangeSolved)
            {
                if (level == 1) return "Read the Control Panel beside the shooting rails for target firing order.";
                return level == 2 ? $"Aim at Target #{TargetOrder[hitStep]} on the back rail." : $"Shoot targets strictly in order: 4 -> 7 -> 9 (next: #{TargetOrder[hitStep]}).";
            }
            if (!searchSolved)
            {
                if (!boxClueFound) return level == 1 ? "Inspect the storage crates & boxes around the range." : "Search Cardboard Box #2 for the cabinet unlock tag.";
                return "Open the Metal Equipment Cabinet now that you read Box #2's tag.";
            }
            return "Insert both collected steel keys into the two circular keyholes on the Range Locker.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"TARGETS HIT: {hitStep}/3 {(rangeSolved ? "(Key #1 Ready)" : "")} | STORAGE: {(searchSolved ? "Key #2 Found" : (boxClueFound ? "Open Cabinet" : "Search Boxes"))}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage72HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.10f, 0.12f, 0.15f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.RangeSteel;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            int[] nums = { 4, 7, 9 };
            for (int i = 0; i < 3; i++)
            {
                int val = nums[i];
                MakeBtn(card.transform, $"Fire_{val}", new Vector2(-175f + i * 175f, -34f), new Vector2(158f, 52f), $"FIRE #{val}", () => ShootTarget(val));
            }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.22f, 0.27f, 0.34f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
