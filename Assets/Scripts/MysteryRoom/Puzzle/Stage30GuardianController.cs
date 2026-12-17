using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage30GuardianController : MonoBehaviour
    {
        public static readonly string[] RelicIds = { "key_stage30_fire", "key_stage30_water", "key_stage30_earth", "key_stage30_air" };
        public static readonly string[] RelicNames = { "Fire", "Water", "Earth", "Air" };
        public static readonly int[] Round1Seq = { 0, 2, 1 };
        public static readonly int[] Round2Seq = { 3, 1, 2, 0 };

        [SerializeField] private Stage30SymbolRelic[] statueRunes = new Stage30SymbolRelic[4];
        [SerializeField] private Transform statueRoot;
        [SerializeField] private LockerController treasureLocker;

        private bool[] relicPlaced = new bool[4];
        private int placedCount;
        private int memoryRound = 1;
        private int memoryStep;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int PlacedCount => placedCount;
        public bool AllRelicsPlaced => placedCount >= 4;
        public int MemoryRound => memoryRound;
        public bool IsSolved => isSolved;

        public void ConfigureGuardian(Stage30SymbolRelic[] runes, Transform statue, LockerController locker)
        {
            statueRunes = runes;
            statueRoot = statue;
            treasureLocker = locker;
            if (treasureLocker != null) treasureLocker.ConfigureExternalLock("Awaken the Guardian Statue & solve its Rune Memory to open the Vault Locker.");
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Find 4 Elemental Symbols around the temple.");
        }

        public void CollectRelic(Stage30SymbolRelic relic)
        {
            int idx = relic.SymbolIndex;
            string id = RelicIds[idx];
            if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(id))
            {
                InventoryManager.Instance.AddKey(new KeyData(id, $"{RelicNames[idx]} Symbol", $"Ancient {RelicNames[idx]} seal for the Guardian Statue.", null, Palette.GoldAccent));
                AudioManager.Instance?.PlaySfx(SfxType.KeyPickup);
                UIManager.Instance?.ShowToast($"{RelicNames[idx]} Symbol Collected!", false, 2.4f);
            }
            relic.gameObject.SetActive(false);
            RefreshUi($"Relic Found! Place symbols on Guardian ({placedCount}/4 placed).");
        }

        public void InteractStatueRune(int idx)
        {
            if (isSolved) return;
            if (!AllRelicsPlaced)
            {
                TryPlaceAllCollectedRelics();
                return;
            }

            int[] target = memoryRound == 1 ? Round1Seq : Round2Seq;
            AudioManager.Instance?.PlayFrequency(280f + idx * 90f, 0.22f, 0.45f);
            if (target[memoryStep] == idx)
            {
                if (idx < statueRunes.Length && statueRunes[idx] != null) statueRunes[idx].SetGlow(Palette.EmeraldSuccess);
                memoryStep++;
                if (memoryStep >= target.Length)
                {
                    if (memoryRound == 1)
                    {
                        memoryRound = 2;
                        memoryStep = 0;
                        StageObjectiveHUD.Instance?.SetStepCompleted(1);
                        AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                        UIManager.Instance?.ShowToast("Round 1 Complete! Watch Round 2 Sequence!", false, 3.0f);
                        RefreshUi("Round 2: Repeat 4-Rune sequence!");
                    }
                    else
                    {
                        isSolved = true;
                        StageObjectiveHUD.Instance?.SetStepCompleted(2);
                        if (statueRoot != null) statueRoot.localPosition += new Vector3(-2.1f, 0f, 0f);
                        if (treasureLocker != null) treasureLocker.SetExternalMechanismSolved(true);
                        AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                        UIManager.Instance?.ShowToast("Guardian Awakened! Secret Treasure Locker Unlocked!", false, 3.5f);
                        RefreshUi("GUARDIAN APPEASED! Open Treasure Locker.");
                    }
                }
                else
                {
                    RefreshUi($"Rune Match ({memoryStep}/{target.Length})");
                }
            }
            else
            {
                memoryStep = 0;
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Wrong Rune! Pattern Reset.", true, 2.2f);
                RefreshUi($"Round {memoryRound} Reset (0/{target.Length})");
            }
        }

        public int TryPlaceAllCollectedRelics()
        {
            if (InventoryManager.Instance == null) return placedCount;
            for (int i = 0; i < 4; i++)
            {
                if (!relicPlaced[i] && InventoryManager.Instance.HasKey(RelicIds[i]))
                {
                    relicPlaced[i] = true;
                    InventoryManager.Instance.MarkKeyUsed(RelicIds[i]);
                    placedCount++;
                    if (i < statueRunes.Length && statueRunes[i] != null) statueRunes[i].SetGlow(Palette.GoldAccent);
                    AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                }
            }

            if (placedCount >= 4)
            {
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
                UIManager.Instance?.ShowToast("All 4 Relics Socketed! Guardian Statue Activated!", false, 3.0f);
                PlayGuardianSequence();
            }
            RefreshUi(placedCount >= 4 ? "Guardian Active! Repeat Rune Sequence." : $"Relics Socketed: {placedCount}/4");
            return placedCount;
        }

        public void PlayGuardianSequence()
        {
            if (!AllRelicsPlaced || isSolved) return;
            int[] seq = memoryRound == 1 ? Round1Seq : Round2Seq;
            StartCoroutine(ShowSeqRoutine(seq));
        }

        private IEnumerator ShowSeqRoutine(int[] seq)
        {
            RefreshUi($"Watching Round {memoryRound} Sequence...");
            for (int i = 0; i < seq.Length; i++)
            {
                int r = seq[i];
                if (r < statueRunes.Length && statueRunes[r] != null) statueRunes[r].SetGlow(Palette.HoloCyan);
                AudioManager.Instance?.PlayFrequency(280f + r * 90f, 0.25f, 0.45f);
                yield return new WaitForSeconds(0.4f);
                if (r < statueRunes.Length && statueRunes[r] != null) statueRunes[r].SetGlow(Palette.GoldAccent);
                yield return new WaitForSeconds(0.1f);
            }
            RefreshUi($"Repeat Round {memoryRound} ({seq.Length} runes)!");
        }

        public string GetNextGuardianHint()
        {
            if (isSolved) return "The Guardian Statue moved aside — open the Treasure Locker!";
            if (!AllRelicsPlaced)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (InventoryManager.Instance == null || (!relicPlaced[i] && !InventoryManager.Instance.HasKey(RelicIds[i])))
                        return $"Search the temple pillars/altars for the {RelicNames[i]} Symbol Relic.";
                }
                return "Approach the Guardian Statue sockets to insert your collected Symbols.";
            }
            int[] seq = memoryRound == 1 ? Round1Seq : Round2Seq;
            return $"Guardian Memory Round {memoryRound}: Press the {RelicNames[seq[Mathf.Clamp(memoryStep, 0, seq.Length - 1)]]} rune next.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"ANCIENT GUARDIAN — {placedCount}/4 SEALS\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("GuardianCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -110f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.10f, 0.08f, 0.05f, 0.92f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.GoldAccent.r, Palette.GoldAccent.g, Palette.GoldAccent.b, 0.65f);

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0, 0.56f); tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 18f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.GoldAccent; hudTxt.alignment = TextAlignmentOptions.Center;

            CreateBtn(card.transform, "WATCH", new Vector2(-232f, -26f), () => PlayGuardianSequence());
            for (int i = 0; i < 4; i++)
            {
                int cap = i;
                CreateBtn(card.transform, RelicNames[i], new Vector2(-84f + i * 104f, -26f), () => InteractStatueRune(cap));
            }
        }

        private void CreateBtn(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject("B_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(96f, 56f);
            go.GetComponent<Image>().color = new Color(0.24f, 0.20f, 0.12f, 1f);
            go.AddComponent<Outline>().effectColor = new Color(Palette.GoldAccent.r, Palette.GoldAccent.g, Palette.GoldAccent.b, 0.65f);
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var txt = tGo.GetComponent<TextMeshProUGUI>(); txt.text = label; txt.fontSize = 17f; txt.fontStyle = FontStyles.Bold; txt.color = Palette.IvoryText; txt.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
