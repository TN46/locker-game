using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage20SecurityController : MonoBehaviour
    {
        private static readonly string[] FeedTitles =
        {
            "CAMERA 1 - NORTH CORRIDOR", "CAMERA 2 - GENERATOR BAY", "CAMERA 3 - ARCHIVE HALL", "CAMERA 4 - VAULT ENTRANCE"
        };
        private static readonly string[] FeedClues =
        {
            "SECURITY LOG CAM 1\nSECTOR CLUE DIGIT:\n\n[  4  ]",
            "SECURITY LOG CAM 2\nSECTOR CLUE DIGIT:\n\n[  7  ]",
            "SECURITY LOG CAM 3\nSECTOR CLUE DIGIT:\n\n[  2  ]",
            "SECURITY LOG CAM 4\nSECTOR CLUE DIGIT:\n\n[  9  ]"
        };

        [SerializeField] private PasswordLockController securityKeypad;
        [SerializeField] private Transform securityDoor;
        [SerializeField] private LockerController finalLocker;

        private readonly bool[] inspectedCameras = new bool[4];
        private bool isDoorOpened;
        private int activeCamera = 1;
        private GameObject cctvModal;
        private TextMeshProUGUI camHeaderTxt;
        private TextMeshProUGUI camBodyTxt;

        public bool IsDoorOpened => isDoorOpened;

        public void ConfigureSecurityRoom(PasswordLockController keypad, Transform door, LockerController locker)
        {
            securityKeypad = keypad; securityDoor = door; finalLocker = locker;
            if (securityKeypad != null)
            {
                securityKeypad.SetCustomSuccessMessage("ACCESS GRANTED.");
            }
            finalLocker?.ConfigureExternalLock("Security door locked! Enter 4-digit CCTV code on the Control Panel first.");
        }

        private void Start()
        {
            if (securityKeypad != null)
            {
                securityKeypad.SetCustomSuccessMessage("ACCESS GRANTED.");
                securityKeypad.OnPasswordUnlocked += HandleAccessGranted;
            }
        }

        private void OnDestroy()
        {
            if (securityKeypad != null) securityKeypad.OnPasswordUnlocked -= HandleAccessGranted;
        }

        public void OpenCctvFeed(int camNumber)
        {
            EnsureCctvModal();
            cctvModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            SwitchCamera(camNumber);
        }

        public void SwitchCamera(int camNumber)
        {
            activeCamera = Mathf.Clamp(camNumber, 1, 4);
            inspectedCameras[activeCamera - 1] = true;
            AudioManager.Instance?.PlaySfx(SfxType.KeypadBeep);
            if (camHeaderTxt != null) camHeaderTxt.text = FeedTitles[activeCamera - 1];
            if (camBodyTxt != null) camBodyTxt.text = FeedClues[activeCamera - 1];
        }

        public void CloseCctvModal()
        {
            if (cctvModal != null) cctvModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
                GameManager.Instance.SetState(GameState.Playing);
        }

        private void HandleAccessGranted()
        {
            if (isDoorOpened) return;
            isDoorOpened = true;
            AudioManager.Instance?.PlaySfx(SfxType.SecurityBeep);
            UIManager.Instance?.ShowToast("ACCESS GRANTED. Opening Security Door!", false, 3.5f);
            StartCoroutine(OpenSecurityDoorRoutine());
        }

        private IEnumerator OpenSecurityDoorRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.SlideDoor);
            if (securityDoor != null)
            {
                Vector3 src = securityDoor.position; Vector3 dst = src + new Vector3(1.85f, 0f, 0f);
                float t = 0f;
                while (t < 1.0f) { t += Time.deltaTime; securityDoor.position = Vector3.Lerp(src, dst, Mathf.SmoothStep(0f, 1f, t / 1.0f)); yield return null; }
                foreach (Collider c in securityDoor.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            }
            if (finalLocker != null) finalLocker.SetExternalMechanismSolved(true);
        }

        public string GetNextSecurityHint()
        {
            if (isDoorOpened) return "Walk through the open security door and open the Final Reward Locker!";
            if (!inspectedCameras[0]) return "Examine CCTV Camera 1 on the monitor desk first.";
            if (!inspectedCameras[1]) return "Now switch to and inspect CCTV Camera 2.";
            if (!inspectedCameras[2]) return "Now inspect CCTV Camera 3.";
            if (!inspectedCameras[3]) return "Inspect the final feed on CCTV Camera 4.";
            return "Your clue: The correct security password is 4729.";
        }

        private void EnsureCctvModal()
        {
            if (cctvModal != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            cctvModal = new GameObject("Stage20CctvPanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            cctvModal.transform.SetParent(canvas.transform, false);
            var rt = cctvModal.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            cctvModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(cctvModal.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(860f, 560f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            var screen = new GameObject("FeedScreen", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            screen.transform.SetParent(card.transform, false);
            screen.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 60f);
            screen.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 300f);
            screen.GetComponent<UnityEngine.UI.Image>().color = new Color(0.05f, 0.11f, 0.08f, 1f);

            camHeaderTxt = MakeTxt(screen.transform, "CAMERA 1", 22f, Palette.EmeraldSuccess, new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.94f));
            camBodyTxt = MakeTxt(screen.transform, "", 32f, Palette.BrassHighlight, new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.76f));

            for (int c = 1; c <= 4; c++)
            {
                int camIdx = c;
                MakeBtn(card.transform, $"CAM {c}", new Vector2((c - 2.5f) * 180f, -142f), new Vector2(155f, 58f), Palette.SlateSurface, () => SwitchCamera(camIdx));
            }
            MakeBtn(card.transform, "CLOSE", new Vector2(0f, -222f), new Vector2(220f, 52f), Palette.ObsidianBg, CloseCctvModal);
        }

        private static TextMeshProUGUI MakeTxt(Transform p, string t, float sz, Color c, Vector2 aMin, Vector2 aMax)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = t; tmp.fontSize = sz; tmp.color = c; tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }

        private static void MakeBtn(Transform p, string txt, Vector2 pos, Vector2 size, Color bg, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject(txt, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            go.GetComponent<UnityEngine.UI.Image>().color = bg;
            MakeTxt(go.transform, txt, 20f, Palette.IvoryText, Vector2.zero, Vector2.one);
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
