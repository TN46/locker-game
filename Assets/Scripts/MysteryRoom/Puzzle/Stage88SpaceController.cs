using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage88SpaceController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage88_k1";
        public const string Key2Id = "key_stage88_k2";
        public const string Key3Id = "key_stage88_k3";
        // Planets: Mercury(0) -> Earth(1) -> Mars(2) -> Saturn(3) [Target order: 1, 2, 3]
        private static readonly string[] PlanetNames = { "Venus", "Earth", "Mars", "Saturn" };

        [SerializeField] private Transform[] zeroGCores = new Transform[2];
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private KeyItem key3Item;

        private int planetStep; // Needs Earth(1) -> Mars(2) -> Saturn(3)
        private bool planetSolved;
        private int zeroGPos; // Starts 0, target 2 (Docked!)
        private bool zeroGSolved;
        private readonly int[] circuitStates = { 0, 1, 0 }; // Target: { 1, 0, 1 }
        private bool circuitSolved;
        private TextMeshProUGUI hudTxt;

        public bool PlanetSolved => planetSolved;
        public bool ZeroGSolved => zeroGSolved;
        public bool CircuitSolved => circuitSolved;

        public void ConfigureSpace(Transform[] cores, KeyItem k1, KeyItem k2, KeyItem k3)
        {
            zeroGCores = cores;
            key1Item = k1;
            key2Item = k2;
            key3Item = k3;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
            if (key3Item != null) key3Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(88))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(88, "planet")) { planetSolved = true; planetStep = 3; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(88, "zerog")) { zeroGSolved = true; zeroGPos = 2; key2Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(88, "circuit")) { circuitSolved = true; key3Item?.SetRevealed(true); }
            }
            EnsureHud();
            RefreshUi();
        }

        public bool SelectPlanet(int idx)
        {
            if (planetSolved) return true;
            AudioManager.Instance?.PlaySfx(SfxType.HologramLock);
            if (idx == planetStep + 1)
            {
                planetStep++;
                if (planetStep >= 3)
                {
                    planetSolved = true;
                    SaveManager.Instance?.RecordPuzzleSolved(88, "planet");
                    if (key1Item != null) key1Item.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Planetary Nav Order (Earth -> Mars -> Saturn) Locked -> Key #1!", false, 3.8f);
                }
                RefreshUi();
                return true;
            }
            planetStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast($"Orbital Mismatch ({PlanetNames[Mathf.Clamp(idx, 0, 3)]})! Order: Earth -> Mars -> Saturn.", true, 2.4f);
            RefreshUi();
            return false;
        }

        public bool AlignZeroGCores(int delta)
        {
            if (zeroGSolved) return true;
            zeroGPos = Mathf.Clamp(zeroGPos + delta, 0, 2);
            AudioManager.Instance?.PlaySfx(SfxType.GravityShift);
            if (zeroGCores != null)
                for (int i = 0; i < zeroGCores.Length; i++)
                    if (zeroGCores[i] != null) zeroGCores[i].localPosition = new Vector3(-0.35f + i * 0.7f, 0.9f + zeroGPos * 0.25f, 2.4f);
            if (zeroGPos == 2)
            {
                zeroGSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(88, "zerog");
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Zero-G Cores Docked! Key #2 Unlocked!", false, 3.6f);
            }
            RefreshUi();
            return zeroGSolved;
        }

        public bool RotateCircuit(int idx)
        {
            if (circuitSolved || idx < 0 || idx >= 3) return true;
            circuitStates[idx] = (circuitStates[idx] + 1) % 2;
            AudioManager.Instance?.PlaySfx(SfxType.SparkZap);
            if (circuitStates[0] == 1 && circuitStates[1] == 0 && circuitStates[2] == 1)
            {
                circuitSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(88, "circuit");
                if (key3Item != null) key3Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("Spaceship Circuit Bridged! Key #3 Released!", false, 3.6f);
            }
            RefreshUi();
            return circuitSolved;
        }

        public string GetGraduatedHint(int level)
        {
            if (!planetSolved) return "Tap Planets on the Holo Screen in solar outward order: Earth -> Mars -> Saturn.";
            if (!zeroGSolved) return "Press THRUST ZERO-G UP twice until Floating Cores reach Dock level 2/2.";
            if (!circuitSolved) return "Toggle Circuit Nodes 1, 2, and 3 once from initial state (Target: 1-0-1).";
            return "Insert all 3 Space Keys into the glowing blue vault keyholes.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"PLANETS: {planetStep}/3 | ZERO-G: {zeroGPos}/2 | CIRCUIT: {circuitStates[0]}-{circuitStates[1]}-{circuitStates[2]}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage88HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(620f, 134f);
            card.GetComponent<Image>().color = new Color(0.05f, 0.08f, 0.16f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.CyberNeon;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.CyberNeon; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "ZGBtn", new Vector2(-215f, -34f), new Vector2(150f, 52f), "ZERO-G +1", () => AlignZeroGCores(1));
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                MakeBtn(card.transform, $"C{i}", new Vector2(-40f + i * 115f, -34f), new Vector2(105f, 52f), $"WIRE {i + 1}", () => RotateCircuit(idx));
            }
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.10f, 0.18f, 0.34f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.CyberNeon;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
