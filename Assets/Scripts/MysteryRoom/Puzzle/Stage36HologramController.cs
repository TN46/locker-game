using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage36HologramController : MonoBehaviour
    {
        public const string SecurityCode = "6184";

        [SerializeField] private Stage36HoloCore[] cores = new Stage36HoloCore[3];
        [SerializeField] private TextMeshPro worldCodeDisplay;
        [SerializeField] private PasswordLockController passwordLock;

        private bool isAligned;
        private TextMeshProUGUI hudTxt;

        public bool IsAligned => isAligned;

        public void ConfigureHologram(Stage36HoloCore[] coreArr, TextMeshPro worldDisplay, PasswordLockController lockCtrl)
        {
            cores = coreArr;
            worldCodeDisplay = worldDisplay;
            passwordLock = lockCtrl;
            if (worldCodeDisplay != null) worldCodeDisplay.text = "ALIGN SHARDS";
        }

        private void Start()
        {
            EnsureHud();
            RefreshHud();
        }

        public void OnCoreAdjusted(Stage36HoloCore c)
        {
            AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            CheckAllAligned();
            RefreshHud();
        }

        public void AlignAllForTest()
        {
            if (cores == null) return;
            for (int i = 0; i < cores.Length; i++)
                if (cores[i] != null) cores[i].SetRotationDirect(cores[i].TargetRotation);
            CheckAllAligned();
            RefreshHud();
        }

        private void CheckAllAligned()
        {
            if (isAligned || cores == null) return;
            for (int i = 0; i < cores.Length; i++)
                if (cores[i] != null && !cores[i].IsAligned) return;

            isAligned = true;
            if (worldCodeDisplay != null)
            {
                worldCodeDisplay.text = SecurityCode;
                worldCodeDisplay.color = Palette.GoldAccent;
            }
            StageObjectiveHUD.Instance?.SetStepCompleted(0);
            StageObjectiveHUD.Instance?.SetStepCompleted(1);
            AudioManager.Instance?.PlaySfx(SfxType.HologramLock);
            UIManager.Instance?.ShowToast($"Hologram Locked! Security Code Projected: {SecurityCode}", false, 4.0f);
        }

        public string GetNextHologramHint()
        {
            if (!isAligned && cores != null)
            {
                for (int i = 0; i < cores.Length; i++)
                    if (cores[i] != null && !cores[i].IsAligned)
                        return $"Rotate Hologram Shard #{i + 1} to {cores[i].TargetRotation}°.";
            }
            return $"Your clue: The projected security locker code is {SecurityCode}.";
        }

        private void RefreshHud()
        {
            if (hudTxt == null) return;
            int cnt = 0;
            if (cores != null) for (int i = 0; i < cores.Length; i++) if (cores[i] != null && cores[i].IsAligned) cnt++;
            hudTxt.text = isAligned
                ? $"HOLOGRAM COMPLETE — CODE: {SecurityCode}"
                : $"HOLOGRAM ALIGNMENT: {cnt}/3 SHARDS";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("HoloHudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -108f); rt.sizeDelta = new Vector2(540f, 126f);
            card.GetComponent<Image>().color = new Color(0.04f, 0.12f, 0.16f, 0.92f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.65f);

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0, 0.54f); tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 18f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.HoloCyan; hudTxt.alignment = TextAlignmentOptions.Center;

            for (int i = 0; i < 3; i++)
            {
                int cap = i;
                var b = new GameObject("H_" + i, typeof(RectTransform), typeof(Image), typeof(Button));
                b.transform.SetParent(card.transform, false);
                var br = b.GetComponent<RectTransform>(); br.anchoredPosition = new Vector2(-164f + i * 164f, -28f); br.sizeDelta = new Vector2(150f, 56f);
                b.GetComponent<Image>().color = new Color(0.10f, 0.30f, 0.44f, 1f);
                b.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.65f);
                var lGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
                lGo.transform.SetParent(b.transform, false);
                var lr = lGo.GetComponent<RectTransform>(); lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
                var lt = lGo.GetComponent<TextMeshProUGUI>(); lt.text = $"SHARD {i + 1}"; lt.fontSize = 18f; lt.fontStyle = FontStyles.Bold; lt.color = Palette.IvoryText; lt.alignment = TextAlignmentOptions.Center;
                b.GetComponent<Button>().onClick.AddListener(() => { if (cores != null && cap < cores.Length && cores[cap] != null) cores[cap].RotateCoreStep(); });
            }
        }
    }
}
