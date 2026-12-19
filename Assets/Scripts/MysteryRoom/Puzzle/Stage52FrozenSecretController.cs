using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage52FrozenSecretController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string KeyId = "key_stage52_ice";
        public static readonly string[] TempLabels = { "OFF", "WARM", "MELT (HIGH)" };

        [SerializeField] private GameObject keyIceBlockVisual;
        [SerializeField] private KeyItem rewardKey;

        private int heaterLevel = 0; // target 2 (MELT)
        private bool channelRight = false; // target true (RIGHT)
        private bool keyFreed;
        private TextMeshProUGUI hudTxt;

        public int HeaterLevel => heaterLevel;
        public bool ChannelRight => channelRight;
        public bool KeyFreed => keyFreed;

        public void ConfigureFrozen(GameObject iceVisual, KeyItem keyItem)
        {
            keyIceBlockVisual = iceVisual;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void CycleHeater()
        {
            if (keyFreed) return;
            heaterLevel = (heaterLevel + 1) % 3;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            UIManager.Instance?.ShowToast($"Heater Output: {TempLabels[heaterLevel]}", false, 1.8f);
            RefreshUi();
        }

        public void SetHeaterLevel(int lvl)
        {
            if (keyFreed) return;
            heaterLevel = Mathf.Clamp(lvl, 0, 2);
            RefreshUi();
        }

        public void ToggleChannel()
        {
            if (keyFreed) return;
            channelRight = !channelRight;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            UIManager.Instance?.ShowToast($"Water Channel Directed: {(channelRight ? "RIGHT (Key Basin)" : "LEFT (Drain)")}", false, 2.0f);
            RefreshUi();
        }

        public bool AttemptMeltBlock(int blockIdx)
        {
            if (keyFreed) return true;
            if (heaterLevel < 2)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Temperature too low! Raise Heater to MELT (HIGH) first.", true, 2.5f);
                return false;
            }
            if (blockIdx == 0)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Decoy Ice Block melted into floor drain — zero key inside!", true, 2.5f);
                return false;
            }
            if (!channelRight)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Wrong Water Channel! Direct channel valve to RIGHT before melting Key Block!", true, 2.8f);
                return false;
            }

            keyFreed = true;
            if (keyIceBlockVisual != null) keyIceBlockVisual.transform.localScale = new Vector3(1f, 0.15f, 1f);
            if (rewardKey != null) rewardKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Ice Melted Safely! Frozen Key Released!", false, 3.4f);
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (keyFreed)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Collect the Frozen Golden Key from the melted right basin.";
                return "Use the collected key on the locker keyhole.";
            }
            if (heaterLevel < 2)
                return level == 1 ? "Warm up the room's industrial heater first." : "Cycle the Heater Control to MELT (HIGH).";
            if (!channelRight)
                return level == 2 ? "Check which water channel catches the key." : "Switch the Water Channel Valve to RIGHT, then melt the Key Ice Block.";
            return "Interact with the Right Key Ice Block to melt it.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = keyFreed
                ? "KEY ICE MELTED — Collect Key in Basin!"
                : $"HEATER: {TempLabels[heaterLevel]} | CHANNEL: {(channelRight ? "RIGHT" : "LEFT")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage52HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(560f, 134f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.12f, 0.18f, 0.90f);
            card.AddComponent<Outline>().effectColor = new Color(0.45f, 0.85f, 1f);

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 17f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = new Color(0.75f, 0.95f, 1f); hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "HeatBtn", new Vector2(-135f, -34f), new Vector2(215f, 54f), "CYCLE HEATER", () => CycleHeater());
            MakeBtn(card.transform, "ChanBtn", new Vector2(135f, -34f), new Vector2(215f, 54f), "SWITCH CHANNEL", () => ToggleChannel());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.14f, 0.25f, 0.36f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
