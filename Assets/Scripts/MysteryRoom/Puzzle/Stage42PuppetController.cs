using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage42PuppetController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly int[] TargetHeights = { 1, 2, 0 }; // 0=Low, 1=Mid, 2=High
        public static readonly string[] HeightNames = { "LOW", "MID", "HIGH" };
        public const string KeyId = "key_stage42_puppet";

        [SerializeField] private Transform[] puppets = new Transform[3];
        [SerializeField] private Transform hiddenCompartment;
        [SerializeField] private KeyItem rewardKey;

        private int[] currentHeights = { 0, 0, 2 };
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public int[] CurrentHeights => currentHeights;
        public bool IsSolved => isSolved;

        public void ConfigurePuppetStage(Transform[] puppetTransforms, Transform compartment, KeyItem keyItem)
        {
            puppets = puppetTransforms;
            hiddenCompartment = compartment;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
            SyncPuppetPositions();
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void PullLever(int idx)
        {
            if (isSolved || idx < 0 || idx >= 3) return;
            currentHeights[idx] = (currentHeights[idx] + 1) % 3;
            SyncPuppetPositions();
            AudioManager.Instance?.PlaySfx(SfxType.CraneMove);
            CheckSolved();
            RefreshUi();
        }

        private void SyncPuppetPositions()
        {
            if (puppets == null) return;
            float[] ys = { 0.85f, 1.35f, 1.85f };
            for (int i = 0; i < puppets.Length && i < 3; i++)
            {
                if (puppets[i] != null)
                {
                    Vector3 p = puppets[i].position;
                    puppets[i].position = new Vector3(p.x, ys[currentHeights[i]], p.z);
                }
            }
        }

        private void CheckSolved()
        {
            for (int i = 0; i < 3; i++)
                if (currentHeights[i] != TargetHeights[i]) return;

            isSolved = true;
            if (hiddenCompartment != null) hiddenCompartment.localPosition += new Vector3(0.75f, 0f, 0f);
            if (rewardKey != null) rewardKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Marionettes Aligned! Stage Compartment opened!", false, 3.2f);
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Collect the Puppet Key inside the opened stage compartment.";
                return "Use the Puppet Key on the locker keyhole.";
            }
            if (level == 1) return "Examine the Shadow Cue poster beside the stage showing puppet elevation heights.";
            if (level == 2) return "Use the 3 theatre levers or HUD buttons until Left=MID, Center=HIGH, Right=LOW.";
            for (int i = 0; i < 3; i++)
                if (currentHeights[i] != TargetHeights[i])
                    return $"Pull Lever #{i + 1} until Puppet #{i + 1} reaches {HeightNames[TargetHeights[i]]}.";
            return "All puppets match!";
        }

        private void RefreshUi()
        {
            if (hudTxt != null)
                hudTxt.text = $"PUPPETS: L={HeightNames[currentHeights[0]]} | C={HeightNames[currentHeights[1]]} | R={HeightNames[currentHeights[2]]}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage42HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -108f); rt.sizeDelta = new Vector2(560f, 132f);
            card.GetComponent<Image>().color = new Color(0.14f, 0.05f, 0.07f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0, 0.56f); tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 18f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 3; i++)
            {
                int cap = i;
                var b = new GameObject($"LevBtn_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                b.transform.SetParent(card.transform, false);
                var br = b.GetComponent<RectTransform>(); br.anchoredPosition = new Vector2((i - 1) * 176f, -26f); br.sizeDelta = new Vector2(160f, 58f);
                b.GetComponent<Image>().color = Palette.VelvetCurtain;
                b.AddComponent<Outline>().effectColor = Palette.BrassAccent;
                var lGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI)); lGo.transform.SetParent(b.transform, false);
                var lr = lGo.GetComponent<RectTransform>(); lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
                var lt = lGo.GetComponent<TextMeshProUGUI>(); lt.text = $"LEVER {i + 1}"; lt.fontSize = 18f; lt.fontStyle = FontStyles.Bold; lt.color = Palette.IvoryText; lt.alignment = TextAlignmentOptions.Center;
                b.GetComponent<Button>().onClick.AddListener(() => PullLever(cap));
            }
        }
    }
}
