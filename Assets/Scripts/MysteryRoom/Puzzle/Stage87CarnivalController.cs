using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage87CarnivalController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage87_k1";
        public const string Key2Id = "key_stage87_k2";
        public const string Key3Id = "key_stage87_k3";
        private static readonly string[] WheelLabels = { "CLOWN", "DUCK", "JACKPOT", "TICKET" };

        [SerializeField] private Transform wheelTransform;
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private bool redPopped, goldPopped, balloonSolved;
        private bool starRing, crownRing, ringSolved;
        private int wheelSlot;
        private float wheelTimer;
        private bool wheelSolved;
        private TextMeshProUGUI hudTxt;

        public bool BalloonSolved => balloonSolved;
        public bool RingSolved => ringSolved;
        public bool WheelSolved => wheelSolved;

        public void ConfigureCarnival(Transform wheel, KeyItem k1, KeyItem k2, KeyItem k3)
        {
            wheelTransform = wheel;
            key1Item = k1;
            key2Item = k2;
            key3Item = k3;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
            if (key3Item != null) key3Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(87))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(87, "balloon")) { balloonSolved = true; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(87, "ring")) { ringSolved = true; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(87, "wheel")) { wheelSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        private void Update()
        {
            if (wheelSolved) return;
            wheelTimer += Time.deltaTime;
            wheelSlot = Mathf.FloorToInt(wheelTimer * 1.35f) % 4;
            if (wheelTransform != null) wheelTransform.Rotate(0f, 0f, 110f * Time.deltaTime);
            RefreshUi();
        }

        public void ForceWheelJackpotForTest() { wheelSlot = 2; }

        public bool ShootBalloon(int colorIdx) // 0=Red, 1=Gold, 2=Blue(decoy)
        {
            if (balloonSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.Gunshot);
            if (colorIdx == 0) redPopped = true;
            else if (colorIdx == 1) goldPopped = true;
            else
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Confetti Dud! Ticket Clue says: Shoot ONLY RED and GOLD balloons!", true, 2.3f);
                return false;
            }
            if (redPopped && goldPopped)
            {
                balloonSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(87, "balloon");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Red & Gold Balloons Popped! Prize Shelf Dropped Key #1!", false, 3.6f);
            }
            RefreshUi();
            return true;
        }

        public bool TossRingOnPole(int poleIdx) // 0=Skull(decoy), 1=Star, 2=Crown
        {
            if (ringSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.RingToss);
            if (poleIdx == 1) starRing = true;
            else if (poleIdx == 2) crownRing = true;
            else
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Bounced off Skull Pole! Aim for Star & Crown Poles.", true, 2.2f);
                return false;
            }
            if (starRing && crownRing)
            {
                ringSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(87, "ring");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Ring Toss Winner (Star & Crown)! Counter Revealed Key #2!", false, 3.6f);
            }
            RefreshUi();
            return true;
        }

        public bool StopPrizeWheel()
        {
            if (wheelSolved) return true;
            if (wheelSlot == 2)
            {
                wheelSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(87, "wheel");
                if (key3Item != null) key3Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.MagicChime);
                UIManager.Instance?.ShowToast("JACKPOT WHEEL! Key #3 Won!", false, 3.6f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast($"Stopped on {WheelLabels[wheelSlot]} — tap STOP WHEEL when HUD reads JACKPOT!", true, 2.3f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!balloonSolved) return "Shoot ONLY the Red and Gold balloons on the booth.";
            if (!ringSolved) return "Toss rings onto the Star Pole and Crown Pole.";
            if (!wheelSolved) return "Press STOP WHEEL when HUD shows WHEEL: JACKPOT.";
            return "Insert all 3 Carnival Keys into the Prize Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"BALLOONS: {(balloonSolved ? "OK" : $"{(redPopped ? 1 : 0) + (goldPopped ? 1 : 0)}/2")} | RINGS: {(ringSolved ? "OK" : $"{(starRing ? 1 : 0) + (crownRing ? 1 : 0)}/2")} | WHEEL: {(wheelSolved ? "JACKPOT!" : WheelLabels[wheelSlot])}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage87HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.16f, 0.07f, 0.14f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.CrystalMagenta;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "StopW", new Vector2(0f, -34f), new Vector2(260f, 52f), "STOP PRIZE WHEEL", () => StopPrizeWheel());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.30f, 0.12f, 0.25f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassHighlight;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
