using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage56LighthouseController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string LensId = "item_stage56_lens";
        public const string FilterId = "item_stage56_filter";
        private static readonly int[] TargetAngles = { 45, 135, 180 };

        [SerializeField] private LockerController externalLocker;
        [SerializeField] private Transform beamRig;

        private bool opticsInstalled;
        private int angleDeg = 0;
        private int signalStep = 0;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public bool OpticsInstalled => opticsInstalled;
        public int AngleDegrees => angleDeg;
        public int SignalStep => signalStep;
        public bool IsSolved => isSolved;

        public void ConfigureLighthouse(LockerController locker, Transform rig)
        {
            externalLocker = locker;
            beamRig = rig;
            if (externalLocker != null) externalLocker.ConfigureExternalLock("Restore optics and transmit beacons 45° -> 135° -> 180° first!");
        }

        private void Awake()
        {
            if (externalLocker != null && !isSolved)
                externalLocker.ConfigureExternalLock("Restore optics and transmit beacons 45° -> 135° -> 180° first!");
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi();
        }

        public bool InstallOptics()
        {
            if (opticsInstalled) return true;
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(LensId) || !InventoryManager.Instance.HasKey(FilterId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect both the Fresnel Lens and Amber Filter first!", true, 2.5f);
                return false;
            }
            InventoryManager.Instance.MarkKeyUsed(LensId);
            InventoryManager.Instance.MarkKeyUsed(FilterId);
            opticsInstalled = true;
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Optical Assembly Restored! Now signal 45° -> 135° -> 180°.", false, 3.2f);
            RefreshUi();
            return true;
        }

        public void StepAngle()
        {
            if (isSolved) return;
            angleDeg = (angleDeg + 45) % 360;
            if (beamRig != null) beamRig.localRotation = Quaternion.Euler(0f, angleDeg, 0f);
            AudioManager.Instance?.PlaySfx(SfxType.ButtonClick);
            RefreshUi();
        }

        public void SetAngle(int deg)
        {
            if (isSolved) return;
            angleDeg = ((deg % 360) + 360) % 360;
            if (beamRig != null) beamRig.localRotation = Quaternion.Euler(0f, angleDeg, 0f);
            RefreshUi();
        }

        public bool LockCoastalSignal()
        {
            if (isSolved) return true;
            if (!opticsInstalled)
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Install the Lens & Amber Filter onto the lamp rig first!", true, 2.5f);
                return false;
            }
            if (angleDeg == TargetAngles[signalStep])
            {
                signalStep++;
                AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                if (signalStep >= 3)
                {
                    isSolved = true;
                    externalLocker?.SetExternalMechanismSolved(true);
                    AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                    UIManager.Instance?.ShowToast("All 3 Coastal Markers Signaled! Lighthouse Locker Unlocked!", false, 3.8f);
                }
                else
                {
                    UIManager.Instance?.ShowToast($"Beacon Marker #{signalStep}/3 Acknowledged ({angleDeg}°)!", false, 2.2f);
                }
                RefreshUi();
                return true;
            }

            signalStep = 0;
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast($"No Ship Response at {angleDeg}°! Signal Sequence Reset.", true, 2.4f);
            RefreshUi();
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (isSolved) return "All beacons aligned — open the Lighthouse Locker now.";
            if (!opticsInstalled)
            {
                if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(LensId))
                    return "Find and collect the Fresnel Lens from the lighthouse crate.";
                if (!InventoryManager.Instance.HasKey(FilterId))
                    return "Find and collect the Amber Filter on the coastal chart table.";
                return "Interact with the Lamp Rig to install the Lens & Amber Filter.";
            }
            if (level == 1) return "Read the Coastal Chart Map for the 3 lighthouse bearings in order.";
            return $"Rotate the Beacon to {TargetAngles[signalStep]}° and press SEND SIGNAL (Step {signalStep + 1}/3).";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = isSolved
                ? "LIGHTHOUSE SIGNALS COMPLETE — Locker Open!"
                : $"OPTICS: {(opticsInstalled ? "Active" : "Missing")} | BEAM: {angleDeg}° | SIGNALS: {signalStep}/3";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage56HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(580f, 134f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.11f, 0.16f, 0.90f);
            card.AddComponent<Outline>().effectColor = Palette.BrassAccent;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 16.5f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "RotBtn", new Vector2(-135f, -34f), new Vector2(220f, 54f), "ROTATE +45°", () => StepAngle());
            MakeBtn(card.transform, "SigBtn", new Vector2(135f, -34f), new Vector2(220f, 54f), "SEND SIGNAL", () => LockCoastalSignal());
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
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 16f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
