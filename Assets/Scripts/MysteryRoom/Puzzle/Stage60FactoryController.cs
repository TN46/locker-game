using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage60FactoryController : MonoBehaviour, IThreeLevelHintProvider
    {
        public static readonly string[] MachineNames = { "Hydraulic Press", "Steam Turbine", "Reactor Core" };

        [SerializeField] private LockerController externalLocker;
        [SerializeField] private Transform heavyCrate;

        private bool crateOnPlate;
        private int routeMode = 0; // 0=IDLE, 1=LEFT, 2=LEFT+FWD (Target)
        private int shutdownStep = 0; // 0 -> Press(0) -> Turbine(1) -> Core(2)
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool CrateOnPlate => crateOnPlate;
        public int ShutdownStep => shutdownStep;
        public bool IsSolved => isSolved;

        public void ConfigureFactory(LockerController locker, Transform crate)
        {
            externalLocker = locker;
            heavyCrate = crate;
            if (externalLocker != null) externalLocker.ConfigureExternalLock("Route crate onto safety plate and shut down Press -> Turbine -> Core first!");
        }

        private void Awake()
        {
            if (externalLocker != null && !isSolved)
                externalLocker.ConfigureExternalLock("Route crate onto safety plate and shut down Press -> Turbine -> Core first!");
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public void CycleConveyorRoute()
        {
            if (crateOnPlate) return;
            routeMode = (routeMode + 1) % 3;
            AudioManager.Instance?.PlaySfx(SfxType.ConveyorHum);
            if (routeMode == 2)
            {
                crateOnPlate = true;
                if (heavyCrate != null) heavyCrate.localPosition += new Vector3(-1.4f, 0f, 1.2f);
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("Crate Engaged Pressure Plate! Now shut down Press -> Turbine -> Core.", false, 3.6f);
            }
            else
            {
                UIManager.Instance?.ShowToast($"Conveyor Route Mode {routeMode}/2 (Needs LEFT + FORWARD)", false, 2.0f);
            }
            RefreshUi();
        }

        public void RouteCrateToPlate()
        {
            if (crateOnPlate) return;
            routeMode = 2;
            crateOnPlate = true;
            if (heavyCrate != null) heavyCrate.localPosition += new Vector3(-1.4f, 0f, 1.2f);
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            RefreshUi();
        }

        public bool ShutdownMachine(int idx)
        {
            if (isSolved) return true;
            if (!crateOnPlate)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Engage the Crate Pressure Plate first before cutting power!", true, 2.5f);
                return false;
            }
            if (idx == shutdownStep)
            {
                shutdownStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (shutdownStep >= 3)
                {
                    isSolved = true;
                    externalLocker?.SetExternalMechanismSolved(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("Factory Safely Decommissioned! Master Locker Unlocked!", false, 3.8f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"{MachineNames[idx]} Offline ({shutdownStep}/3)", false, 2.2f);
                }
                RefreshUi();
                return true;
            }

            shutdownStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Dependency Overload! Shutdown order reset (Press -> Turbine -> Core).", true, 2.6f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return "Factory shutdown complete — open the Master Locker.";
            if (!crateOnPlate)
                return level == 1 ? "Engage the heavy crate pressure plate via the conveyor controls." : "Route the conveyor to LEFT + FORWARD so the crate hits the plate.";
            if (level == 1) return "Read the Machine Dependency Chart to shut down all 3 units safely.";
            return $"Shut down '{MachineNames[shutdownStep]}' next (Step {shutdownStep + 1}/3).";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? "FACTORY SHUTDOWN COMPLETE — Locker Unlocked!"
                : $"PLATE: {(crateOnPlate ? "ENGAGED" : "Empty")} | SHUTDOWN: {shutdownStep}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage60HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.10f, 0.08f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "RouteBtn", new Vector2(0f, -34f), new Vector2(280f, 54f), "ROUTE CONVEYOR CRATE", () => CycleConveyorRoute());
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.20f, 0.24f, 0.28f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
