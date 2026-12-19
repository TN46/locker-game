using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage43ClockworkController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] GearKeyIds = { "item_stage43_gearL", "item_stage43_gearM", "item_stage43_gearS" };
        public static readonly string[] GearNames = { "Large Gear", "Medium Gear", "Small Gear" };
        // Alternating meshing directions: 0=CW (+1), 1=CCW (-1), 2=CW (+1)
        public static readonly int[] TargetDirs = { 1, -1, 1 };

        [SerializeField] private GameObject[] installedGearMeshes = new GameObject[3];
        [SerializeField] private LockerController locker;

        private bool[] installed = new bool[3];
        private int[] currentDirs = { -1, 1, -1 };
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool IsSolved => isSolved;

        public void ConfigureClockwork(GameObject[] gearMeshes, LockerController targetLocker)
        {
            installedGearMeshes = gearMeshes;
            locker = targetLocker;
            if (installedGearMeshes != null)
                for (int i = 0; i < installedGearMeshes.Length; i++)
                    if (installedGearMeshes[i] != null) installedGearMeshes[i].SetActive(false);
            if (locker != null) locker.ConfigureExternalLock("Find 3 missing gears, install onto matching shafts, and sync meshing directions.");
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        private void Update()
        {
            if (installedGearMeshes == null) return;
            for (int i = 0; i < 3 && i < installedGearMeshes.Length; i++)
            {
                if (installed[i] && installedGearMeshes[i] != null)
                {
                    float speed = (i == 0 ? 36f : (i == 1 ? 60f : 96f)) * currentDirs[i];
                    installedGearMeshes[i].transform.Rotate(0f, 0f, speed * Time.deltaTime);
                }
            }
        }

        public string GetShaftActionLabel(int idx)
        {
            if (idx < 0 || idx >= 3) return "Shaft";
            if (!installed[idx]) return $"Install {GearNames[idx]} on Shaft #{idx + 1}";
            return $"Flip Gear #{idx + 1} Direction ({(currentDirs[idx] > 0 ? "CW" : "CCW")})";
        }

        public void InteractShaft(int idx)
        {
            if (isSolved || idx < 0 || idx >= 3) return;
            if (!installed[idx])
            {
                if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(GearKeyIds[idx]))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                    UIManager.Instance?.ShowToast($"Need {GearNames[idx]}! Search the workshop shelves/tables.", true, 2.5f);
                    return;
                }
                InventoryManager.Instance.MarkKeyUsed(GearKeyIds[idx]);
                installed[idx] = true;
                if (installedGearMeshes != null && idx < installedGearMeshes.Length && installedGearMeshes[idx] != null)
                    installedGearMeshes[idx].SetActive(true);
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
            }
            else
            {
                currentDirs[idx] = -currentDirs[idx];
                AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            }
            CheckSolved();
            RefreshUi();
        }

        private void CheckSolved()
        {
            for (int i = 0; i < 3; i++)
                if (!installed[i] || currentDirs[i] != TargetDirs[i]) return;

            isSolved = true;
            if (locker != null) locker.SetExternalMechanismSolved(true);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("Clockwork Running! Locker Unlocked!", false, 3.5f);
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return "All gears are synced — open the Clockmaker's Locker!";
            if (level == 1) return "Adjacent meshing gears must spin in opposite directions (Large=CW, Medium=CCW, Small=CW).";
            if (level == 2)
            {
                for (int i = 0; i < 3; i++)
                    if (!installed[i]) return $"Collect the missing {GearNames[i]} from the room and install it on Shaft #{i + 1}.";
            }
            for (int i = 0; i < 3; i++)
                if (currentDirs[i] != TargetDirs[i]) return $"Reverse Gear #{i + 1} so it spins {(TargetDirs[i] > 0 ? "CW" : "CCW")}.";
            return "All gears set!";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            string s = "";
            for (int i = 0; i < 3; i++) s += $"G{i + 1}:{(installed[i] ? (currentDirs[i] > 0 ? "CW" : "CCW") : "EMPTY")}  ";
            hudTxt.text = $"CLOCKWORK MACHINE\n{s}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage43HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -96f); rt.sizeDelta = new Vector2(520f, 76f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.08f, 0.05f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 18f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
