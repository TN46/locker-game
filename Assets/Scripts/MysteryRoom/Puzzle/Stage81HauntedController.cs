using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage81HauntedController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage81_k1";
        public const string Key2Id = "key_stage81_k2";
        public const string Key3Id = "key_stage81_k3";
        private static readonly int[] CandleOrder = { 2, 0, 4, 1, 3 };

        [SerializeField] private GameObject[] candleFlames = new GameObject[5];
        [SerializeField] private Transform ghostTransform;
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private int candleStep;
        private bool candlesSolved;
        private bool doorSolved;
        private bool ghostSolved;
        private float ghostTimer;
        private bool ghostInTargetZone;
        private TextMeshProUGUI hudTxt;

        public bool CandlesSolved => candlesSolved;
        public bool DoorSolved => doorSolved;
        public bool GhostSolved => ghostSolved;

        public void ConfigureHaunted(GameObject[] flames, Transform ghost, KeyItem k1, KeyItem k2, KeyItem k3)
        {
            candleFlames = flames;
            ghostTransform = ghost;
            key1Item = k1;
            key2Item = k2;
            key3Item = k3;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
            if (key3Item != null) key3Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(81))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(81, "candles")) { candlesSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(81, "door")) { doorSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(81, "ghost")) { ghostSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        private void Update()
        {
            ghostTimer += Time.deltaTime;
            float sin = Mathf.Sin(ghostTimer * 1.4f);
            ghostInTargetZone = Mathf.Abs(sin) <= 0.38f;
            if (ghostTransform != null)
            {
                Vector3 p = ghostTransform.localPosition;
                p.x = sin * 1.4f;
                ghostTransform.localPosition = p;
            }
            RefreshUi();
        }

        public void AlignGhostForTest()
        {
            ghostTimer = 0f;
            ghostInTargetZone = true;
        }

        public bool ExtinguishCandle(int idx)
        {
            if (candlesSolved) return true;
            if (idx == CandleOrder[candleStep])
            {
                if (candleFlames != null && idx < candleFlames.Length && candleFlames[idx] != null)
                    candleFlames[idx].SetActive(false);
                candleStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (candleStep >= 5)
                {
                    candlesSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(81, "candles");
                    if (key1Item != null) key1Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("All 5 Candles Snuffed (3-1-5-2-4)! Wall Revealed Key #1!", false, 3.8f);
                }
                RefreshUi();
                return true;
            }
            candleStep = 0;
            if (candleFlames != null)
                for (int i = 0; i < candleFlames.Length; i++) if (candleFlames[i] != null) candleFlames[i].SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Eerie Wind Relights All Candles! Order: C3 -> C1 -> C5 -> C2 -> C4.", true, 2.5f);
            RefreshUi();
            return false;
        }

        public bool OpenHauntedDoor(int doorNum)
        {
            if (doorSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (doorNum == 317)
            {
                doorSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(81, "door");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("True Door #317 (Mirror '713') Unlocked -> Key #2!", false, 3.6f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.GhostWail);
            UIManager.Instance?.ShowToast($"Door #{doorNum} slammed shut! Check the Antique Mirror reflection.", true, 2.4f);
            return false;
        }

        public bool TriggerGhostSwitch()
        {
            if (ghostSolved) return true;
            if (ghostInTargetZone)
            {
                ghostSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(81, "ghost");
                if (key3Item != null) key3Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.GhostWail);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Ghost Shadow Banished inside Seal! Key #3 Revealed!", false, 3.8f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Missed! Wait until HUD reads 'GHOST: OVER SEAL!' then pull switch.", true, 2.4f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!candlesSolved)
                return level == 1 ? "Extinguish the 5 candles in the wall symbol sequence."
                    : $"Snuff Candle #{CandleOrder[candleStep] + 1} next (Order: 3 -> 1 -> 5 -> 2 -> 4).";
            if (!doorSolved)
                return level == 1 ? "Look at the Antique Mirror to reverse the door digits '713'."
                    : "Open Haunted Door #317.";
            if (!ghostSolved)
                return "Watch the patrolling Ghost Shadow and press TRIGGER SEAL SWITCH when HUD says OVER SEAL.";
            return "Insert all 3 Haunted Keys into the three glowing keyholes.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"CANDLES: {candleStep}/5 | DOOR #317: {(doorSolved ? "Open" : "Locked")} | GHOST: {(ghostSolved ? "Banished" : (ghostInTargetZone ? "OVER SEAL!" : "Moving..."))}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage81HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.08f, 0.16f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.CathedralViolet;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "GhostBtn", new Vector2(0f, -34f), new Vector2(280f, 52f), "TRIGGER GHOST SEAL", () => TriggerGhostSwitch());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.22f, 0.14f, 0.30f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
