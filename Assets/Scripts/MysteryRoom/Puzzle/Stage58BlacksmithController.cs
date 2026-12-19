using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage58BlacksmithController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string OreId = "item_stage58_ore";
        public const string MoldId = "item_stage58_mold";
        public const string KeyId = "key_stage58_forged";

        [SerializeField] private KeyItem forgedKey;

        private bool furnaceHot = false;
        private bool smelted = false;
        private int hammerHits = 0; // target 3
        private bool quenched = false;
        private TextMeshProUGUI hudTxt;

        public bool FurnaceHot => furnaceHot;
        public bool Smelted => smelted;
        public int HammerHits => hammerHits;
        public bool Quenched => quenched;

        public void ConfigureForge(KeyItem keyItem)
        {
            forgedKey = keyItem;
            if (forgedKey != null) forgedKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void ToggleFurnaceHeat()
        {
            if (smelted) return;
            furnaceHot = !furnaceHot;
            AudioManager.Instance?.PlaySfx(SfxType.MatchStrike);
            UIManager.Instance?.ShowToast($"Furnace Temperature: {(furnaceHot ? "HIGH (1200°C)" : "LOW (Idle)")}", false, 2.0f);
            RefreshUi();
        }

        public bool SmeltInFurnace()
        {
            if (smelted) return true;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(OreId) || !InventoryManager.Instance.HasKey(MoldId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect both Raw Iron Ore and Key Mold first!", true, 2.5f);
                return false;
            }
            if (!furnaceHot)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Furnace too cold! Switch Furnace Heat to HIGH first!", true, 2.4f);
                return false;
            }
            InventoryManager.Instance.MarkKeyUsed(OreId);
            InventoryManager.Instance.MarkKeyUsed(MoldId);
            smelted = true;
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Molten Key Cast! Hammer it 3 times on the Anvil!", false, 2.8f);
            RefreshUi();
            return true;
        }

        public bool HammerAnvil()
        {
            if (quenched) return true;
            if (!smelted)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Nothing to forge yet — smelt Ore + Mold in a HOT furnace first!", true, 2.5f);
                return false;
            }
            if (hammerHits >= 3)
            {
                UIManager.Instance?.ShowToast("Already shaped! Quench it in the Cooling Tank!", false, 2.0f);
                return true;
            }
            hammerHits++;
            AudioManager.Instance?.PlaySfx(SfxType.ForgeHammer);
            UIManager.Instance?.ShowToast(hammerHits >= 3 ? "Key Forged! Cool it in the Quench Tank!" : $"Hammer Strike ({hammerHits}/3)!", false, 2.0f);
            RefreshUi();
            return true;
        }

        public bool QuenchInWater()
        {
            if (quenched) return true;
            if (!smelted || hammerHits < 3)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Finish smelting and hammering 3 times before quenching!", true, 2.5f);
                return false;
            }
            quenched = true;
            if (forgedKey != null) forgedKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.WaterFill);
            UIManager.Instance?.ShowToast("Key Hardened! Collect the Forged Master Key from the tank!", false, 3.6f);
            RefreshUi();
            return true;
        }

        public string GetGraduatedHint(int level)
        {
            if (quenched)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Forged Master Key beside the Quench Tank.";
                return "Use the Forged Master Key to unlock the workshop locker.";
            }
            if (!smelted)
            {
                if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(OreId))
                    return "Find and collect Raw Iron Ore on the supply rack.";
                if (!InventoryManager.Instance.HasKey(MoldId))
                    return "Find and collect the Key Mold near the anvil.";
                if (!furnaceHot) return "Raise Furnace Heat to HIGH, then smelt the Ore & Mold.";
                return "Interact with the Furnace to cast the molten key.";
            }
            if (hammerHits < 3) return $"Hammer the Anvil {3 - hammerHits} more time(s).";
            return "Quench the glowing key in the Water Tank.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = quenched
                ? "KEY FORGED & QUENCHED — Collect Forged Key!"
                : $"FURNACE: {(furnaceHot ? "HIGH" : "LOW")} | CAST: {(smelted ? "Yes" : "No")} | ANVIL: {hammerHits}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage58HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.08f, 0.05f, 0.90f);
            card.AddComponent<Outline>().effectColor = new Color(0.95f, 0.48f, 0.15f);

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "HeatBtn", new Vector2(0f, -34f), new Vector2(260f, 54f), "TOGGLE FURNACE HEAT", () => ToggleFurnaceHeat());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.45f, 0.18f, 0.08f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassHighlight;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
