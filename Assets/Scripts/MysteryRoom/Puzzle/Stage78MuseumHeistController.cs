using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage78MuseumHeistController : MonoBehaviour, IThreeLevelHintProvider
    {
        public const string Key1Id = "key_stage78_k1";
        public const string Key2Id = "key_stage78_k2";
        public const int AuthenticPaintingIndex = 1; // Painting #2

        [SerializeField] private Transform[] mirrorTransforms = new Transform[2];
        [SerializeField] private Transform authenticPaintingFrame;
        [SerializeField] private KeyItem key1Item;
        [SerializeField] private KeyItem key2Item;
        [SerializeField] private LineRenderer laserBeam;

        private readonly int[] mirrorAngles = { 0, 90 }; // Target: 45, 135
        private bool laserSolved;
        private bool paintingSolved;
        private int selectedPainting = -1;
        private TextMeshProUGUI hudTxt;

        public bool LaserSolved => laserSolved;
        public bool PaintingSolved => paintingSolved;

        public void ConfigureHeist(Transform[] mirrors, Transform paintFrame, KeyItem k1, KeyItem k2, LineRenderer beam)
        {
            mirrorTransforms = mirrors;
            authenticPaintingFrame = paintFrame;
            key1Item = k1;
            key2Item = k2;
            laserBeam = beam;
            if (key1Item != null) key1Item.SetRevealed(false);
            if (key2Item != null) key2Item.SetRevealed(false);
        }

        private void Start()
        {
            if (SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(78))
            {
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(78, "laser")) { laserSolved = true; mirrorAngles[0] = 45; mirrorAngles[1] = 135; key1Item?.SetRevealed(true); }
                if (SaveManager.Instance.IsPuzzlePreviouslySolved(78, "paint")) { paintingSolved = true; key2Item?.SetRevealed(true); }
            }
            UpdateBeamVisual();
            EnsureHud();
            RefreshUi();
        }

        public void RotateMirror(int idx)
        {
            if (laserSolved || idx < 0 || idx >= 2) return;
            mirrorAngles[idx] = (mirrorAngles[idx] + 45) % 180;
            if (mirrorTransforms != null && mirrorTransforms[idx] != null)
                mirrorTransforms[idx].localRotation = Quaternion.Euler(0f, mirrorAngles[idx], 0f);
            AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
            CheckLaserSensor();
            UpdateBeamVisual();
            RefreshUi();
        }

        public void SetMirrorAngles(int a0, int a1)
        {
            if (laserSolved) return;
            mirrorAngles[0] = a0; mirrorAngles[1] = a1;
            CheckLaserSensor();
            UpdateBeamVisual();
            RefreshUi();
        }

        private void CheckLaserSensor()
        {
            if (mirrorAngles[0] == 45 && mirrorAngles[1] == 135)
            {
                laserSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(78, "laser");
                if (key1Item != null) key1Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.LaserHit);
                UIManager.Instance?.ShowToast("Laser Hit Display Case Sensor! Glass Opened -> Key #1!", false, 3.8f);
            }
        }

        private void UpdateBeamVisual()
        {
            if (laserBeam == null) return;
            laserBeam.positionCount = laserSolved ? 4 : 3;
            laserBeam.SetPosition(0, new Vector3(-2.1f, 1.3f, 2.2f));
            laserBeam.SetPosition(1, new Vector3(-0.6f, 1.3f, 2.2f));
            laserBeam.SetPosition(2, new Vector3(0.6f, 1.3f, mirrorAngles[0] == 45 ? 2.2f : 0.8f));
            if (laserSolved) laserBeam.SetPosition(3, new Vector3(2.0f, 1.3f, 2.2f));
        }

        public void InspectPainting(int idx)
        {
            selectedPainting = idx;
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            if (idx == AuthenticPaintingIndex)
                UIManager.Instance?.ShowToast("Painting #2 Detail: 'A. Valmont 1907 — Authentic Museum Seal!' Press CERTIFY.", false, 3.5f);
            else
                UIManager.Instance?.ShowToast($"Painting #{idx + 1} Detail: Forgery brushstroke mismatch!", false, 2.4f);
            RefreshUi();
        }

        public bool CertifyPainting(int idx)
        {
            if (paintingSolved) return true;
            if (idx == AuthenticPaintingIndex)
            {
                paintingSolved = true;
                SaveManager.Instance?.RecordPuzzleSolved(78, "paint");
                if (authenticPaintingFrame != null) authenticPaintingFrame.localPosition += new Vector3(0.95f, 0f, 0f);
                if (key2Item != null) key2Item.SetRevealed(true);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Authentic Valmont Painting Verified! Frame Opened -> Key #2!", false, 3.8f);
                RefreshUi();
                return true;
            }
            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Alarm Buzzer: That painting is a copy! Inspect Painting #2.", true, 2.4f);
            return false;
        }

        public string GetGraduatedHint(int level)
        {
            if (!laserSolved)
                return level == 1 ? "Align the two floor mirrors so the red laser reflects straight across to the glass sensor."
                    : "Set Mirror #1 to 45° and Mirror #2 to 135°.";
            if (!paintingSolved)
                return level == 1 ? "Check the Museum Registry Dossier for the authentic artist ('A. Valmont 1907')."
                    : "Inspect and Certify Painting #2.";
            return "Insert both Museum Keys into the Museum Security Vault.";
        }

        private void RefreshUi()
        {
            if (hudTxt == null) return;
            hudTxt.text = $"LASER MIRRORS: {mirrorAngles[0]}° / {mirrorAngles[1]}° {(laserSolved ? "(Case Open)" : "")} | GALLERY: {(paintingSolved ? "Key #2 Ready" : "Verify Valmont")}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("Stage78HudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -104f); rt.sizeDelta = new Vector2(610f, 134f);
            card.GetComponent<Image>().color = new Color(0.12f, 0.11f, 0.08f, 0.92f);
            card.AddComponent<Outline>().effectColor = Palette.MuseumSandstone;

            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0f, 0.48f); tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(8f, 0f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 15f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.BrassHighlight; hudTxt.alignment = TextAlignmentOptions.Center;

            MakeBtn(card.transform, "M0", new Vector2(-190f, -34f), new Vector2(160f, 52f), "MIRROR 1 +45", () => RotateMirror(0));
            MakeBtn(card.transform, "M1", new Vector2(-15f, -34f), new Vector2(160f, 52f), "MIRROR 2 +45", () => RotateMirror(1));
            MakeBtn(card.transform, "Cert", new Vector2(180f, -34f), new Vector2(190f, 52f), "CERTIFY PAINTING", () => { if (selectedPainting >= 0) CertifyPainting(selectedPainting); });
        }

        private void MakeBtn(Transform p, string n, Vector2 pos, Vector2 sz, string lbl, UnityEngine.Events.UnityAction act)
        {
            var g = new GameObject(n, typeof(RectTransform), typeof(Image), typeof(Button));
            g.transform.SetParent(p, false);
            var rt = g.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = sz;
            g.GetComponent<Image>().color = new Color(0.22f, 0.20f, 0.16f, 0.96f);
            g.AddComponent<Outline>().effectColor = Palette.BrassAccent;
            g.GetComponent<Button>().onClick.AddListener(act);
            var t = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(g.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var tx = t.GetComponent<TextMeshProUGUI>(); tx.text = lbl; tx.fontSize = 15f; tx.fontStyle = FontStyles.Bold; tx.color = Color.white; tx.alignment = TextAlignmentOptions.Center;
        }
    }
}
