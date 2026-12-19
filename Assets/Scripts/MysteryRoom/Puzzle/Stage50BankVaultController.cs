using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage50BankVaultController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string MasterVaultCode = "7384";
        public static readonly int[] TumblerChoices = { 14, 26, 38, 42, 55 };

        [SerializeField] private PasswordLockController masterKeypad;
        [SerializeField] private Renderer[] lockStatusLamps = new Renderer[2];

        private int tumblerIdx = 0; // target index 2 -> 38
        private readonly bool[] breakers = { false, false, false }; // target: { true, false, true }
        private bool lock1Solved;
        private bool lock2Solved;
        private TextMeshProUGUI hudTxt;

        public bool Lock1Solved => lock1Solved;
        public bool Lock2Solved => lock2Solved;
        public bool IsMasterArmed => lock1Solved && lock2Solved;

        public void ConfigureVault(PasswordLockController keypad, Renderer[] lamps)
        {
            masterKeypad = keypad;
            lockStatusLamps = lamps;
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void StepTumbler()
        {
            if (lock1Solved) return;
            tumblerIdx = (tumblerIdx + 1) % TumblerChoices.Length;
            SetTumblerIndex(tumblerIdx);
        }

        public void SetTumblerIndex(int idx)
        {
            if (lock1Solved) return;
            tumblerIdx = ((idx % TumblerChoices.Length) + TumblerChoices.Length) % TumblerChoices.Length;
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (TumblerChoices[tumblerIdx] == 38)
            {
                lock1Solved = true;
                SetLamp(0, Palette.EmeraldSuccess);
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                UIManager.Instance?.ShowToast("Security Lock 1 Disengaged (Sector 38)!", false, 2.5f);
                CheckMasterUnlock();
            }
            RefreshUi();
        }

        public void ToggleBreaker(int idx)
        {
            if (lock2Solved || idx < 0 || idx >= 3) return;
            breakers[idx] = !breakers[idx];
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            if (breakers[0] && !breakers[1] && breakers[2])
            {
                lock2Solved = true;
                SetLamp(1, Palette.EmeraldSuccess);
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("Security Lock 2 Power Override Engaged!", false, 2.5f);
                CheckMasterUnlock();
            }
            RefreshUi();
        }

        private void CheckMasterUnlock()
        {
            if (IsMasterArmed && masterKeypad != null)
            {
                masterKeypad.SetKeypadEnabled(true);
                UIManager.Instance?.ShowToast("Both Auxiliary Locks Bypassed! Master Vault Keypad ARMED.", false, 3.6f);
            }
        }

        private void SetLamp(int i, Color c)
        {
            if (lockStatusLamps == null || i >= lockStatusLamps.Length || lockStatusLamps[i] == null) return;
            Material m = Application.isPlaying ? lockStatusLamps[i].material : lockStatusLamps[i].sharedMaterial;
            m.color = c;
        }

        public string GetGraduatedHint(int level)
        {
            if (!lock1Solved)
            {
                if (level == 1) return "Read the Bank Audit Ledger for the Mechanical Tumbler sector number.";
                if (level == 2) return "Rotate the Vault Tumbler Dial until it locks on Sector 38.";
                return "Set the Vault Tumbler Dial to 38.";
            }
            if (!lock2Solved)
            {
                if (level == 1) return "Check the Vault Circuit Dossier for which three electrical breakers must stay active.";
                if (level == 2) return "Toggle Breakers #1 and #3 ON while keeping Breaker #2 OFF.";
                return "Set Breakers: #1 ON, #2 OFF, #3 ON.";
            }
            if (level == 1) return "Read the Master Vault Transaction Slip for the 4-digit override PIN.";
            return $"Your clue: Enter Master Vault Code {MasterVaultCode} on the armed keypad.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            string l1 = lock1Solved ? "LOCK1:OPEN(38)" : $"LOCK1:DIAL={TumblerChoices[tumblerIdx]}";
            string l2 = lock2Solved ? "LOCK2:ARMED" : $"LOCK2:[{(breakers[0] ? "ON" : "off")}/{(breakers[1] ? "ON" : "off")}/{(breakers[2] ? "ON" : "off")}]";
            hudTxt.text = $"{l1} | {l2}\n{(IsMasterArmed ? "MASTER KEYPAD ARMED!" : "Disengage both auxiliary locks")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage50HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(600f, 134f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.10f, 0.13f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.VaultSteel;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "DialBtn", new Vector2(-200f, -34f), new Vector2(140f, 52f), "DIAL +", () => StepTumbler());
            MakeBtn(card.transform, "B1", new Vector2(-60f, -34f), new Vector2(115f, 52f), "BRK 1", () => ToggleBreaker(0));
            MakeBtn(card.transform, "B2", new Vector2(70f, -34f), new Vector2(115f, 52f), "BRK 2", () => ToggleBreaker(1));
            MakeBtn(card.transform, "B3", new Vector2(200f, -34f), new Vector2(115f, 52f), "BRK 3", () => ToggleBreaker(2));
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.16f, 0.22f, 0.30f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15.5f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
