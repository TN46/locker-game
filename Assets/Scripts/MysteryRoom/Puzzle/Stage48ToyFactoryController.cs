using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage48ToyFactoryController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] PartIds = { "item_stage48_key", "item_stage48_wheel", "item_stage48_paint" };
        public static readonly string[] PartNames = { "Wind-up Key", "Brass Wheel", "Crimson Paint Tin" };
        public const string KeyId = "key_stage48_toy";

        [SerializeField] private GameObject assembledToyVisual;
        [SerializeField] private KeyItem rewardKey;

        private bool toyAssembled;
        private bool dirRight = false; // target: true (RIGHT)
        private bool speedFast = false; // target: true (FAST)
        private bool keyDelivered;
        private TextMeshProUGUI hudTxt;

        public bool ToyAssembled => toyAssembled;
        public bool DirRight => dirRight;
        public bool SpeedFast => speedFast;
        public bool KeyDelivered => keyDelivered;

        public void ConfigureFactory(GameObject toyVis, KeyItem keyItem)
        {
            assembledToyVisual = toyVis;
            rewardKey = keyItem;
            if (assembledToyVisual != null) assembledToyVisual.SetActive(false);
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool TryAssembleToy()
        {
            if (toyAssembled) return true;
            if (InventoryManager.Instance == null) return false;

            for (int i = 0; i < PartIds.Length; i++)
            {
                if (!InventoryManager.Instance.HasKey(PartIds[i]))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast($"Missing Toy Part: {PartNames[i]}!", true, 2.5f);
                    return false;
                }
            }

            for (int i = 0; i < PartIds.Length; i++) InventoryManager.Instance.MarkKeyUsed(PartIds[i]);
            toyAssembled = true;
            if (assembledToyVisual != null) assembledToyVisual.SetActive(true);
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            UIManager.Instance?.ShowToast("Toy Assembled! Now configure Conveyor: RIGHT + FAST!", false, 3.0f);
            TryDeliverToy();
            RefreshUi();
            return true;
        }

        public void ToggleDirection()
        {
            if (keyDelivered) return;
            dirRight = !dirRight;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            TryDeliverToy();
            RefreshUi();
        }

        public void ToggleSpeed()
        {
            if (keyDelivered) return;
            speedFast = !speedFast;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            TryDeliverToy();
            RefreshUi();
        }

        private void TryDeliverToy()
        {
            if (keyDelivered || !toyAssembled) return;
            if (dirRight && speedFast)
            {
                keyDelivered = true;
                if (assembledToyVisual != null) assembledToyVisual.transform.localPosition += new Vector3(1.8f, 0f, 0f);
                if (rewardKey != null) rewardKey.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Conveyor Delivered the Wind-Up Key! Collect it at the chute!", false, 3.5f);
            }
            else if (toyAssembled)
            {
                UIManager.Instance?.ShowToast($"Conveyor running {(dirRight ? "RIGHT" : "LEFT")} ({(speedFast ? "FAST" : "SLOW")}) — check factory specs!", false, 2.2f);
            }
        }

        public string GetGraduatedHint(int level)
        {
            if (keyDelivered)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Golden Factory Key at the right end of the conveyor belt.";
                return "Select the Golden Factory Key and unlock the locker.";
            }
            if (!toyAssembled)
            {
                for (int i = 0; i < PartIds.Length; i++)
                {
                    if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(PartIds[i]))
                        return level == 1
                            ? "Search the toy factory shelves and crates for the 3 missing toy components."
                            : $"Find '{PartNames[i]}' around the workshop and collect it.";
                }
                return "Approach the Assembly Bench to combine the 3 toy parts.";
            }
            if (level == 1) return "Read the Conveyor Spec Sheet to see which direction and speed sends the toy to the chute.";
            if (level == 2) return "Adjust both the Conveyor Direction and Speed switches.";
            return "Set Conveyor Direction = RIGHT and Speed = FAST.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = keyDelivered
                ? "TOY DELIVERED — Collect Factory Key at Right Chute!"
                : $"TOY BENCH: {(toyAssembled ? "Assembled" : "Collect 3 Parts")} | CONVEYOR: {(dirRight ? "RIGHT" : "LEFT")} / {(speedFast ? "FAST" : "SLOW")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage48HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.07f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "DirBtn", new Vector2(-135f, -34f), new Vector2(210f, 54f), "TOGGLE DIR", () => ToggleDirection());
            MakeBtn(card.transform, "SpdBtn", new Vector2(135f, -34f), new Vector2(210f, 54f), "TOGGLE SPEED", () => ToggleSpeed());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.20f, 0.24f, 0.30f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
