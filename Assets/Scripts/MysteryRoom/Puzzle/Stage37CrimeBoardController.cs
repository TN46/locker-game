using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage37CrimeBoardController : MonoBehaviour
    {
        public const string CorrectSuspect = "suspect_vance";
        public const string CorrectLocation = "loc_clocktower";
        public const string CorrectTime = "time_1145";
        public const string KeyId = "key_stage37_safe";

        [SerializeField] private Transform hiddenSafeDoor;
        [SerializeField] private KeyItem safeKey;

        private readonly HashSet<string> cataloged = new HashSet<string>();
        private string selectedSuspect = "";
        private string selectedLocation = "";
        private string selectedTime = "";
        private bool isSolved;
        private GameObject boardModal;
        private TextMeshProUGUI statusTxt;

        public bool IsSolved => isSolved;

        public void ConfigureCrimeScene(Transform safeDoor, KeyItem keyItem)
        {
            hiddenSafeDoor = safeDoor;
            safeKey = keyItem;
            if (safeKey != null) safeKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureBoardModal();
        }

        public void DiscoverEvidence(Stage37EvidenceItem item)
        {
            if (item == null) return;
            cataloged.Add(item.EvidenceId);
            AudioManager.Instance?.PlaySfx(SfxType.KeyPickup);
            UIManager.Instance?.ShowToast($"Evidence Cataloged: {item.ObjectName}", false, 2.8f);
            if (cataloged.Contains(CorrectSuspect) && cataloged.Contains(CorrectLocation) && cataloged.Contains(CorrectTime))
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
        }

        public void OpenEvidenceBoard()
        {
            if (boardModal != null)
            {
                boardModal.SetActive(true);
                GameManager.Instance?.SetState(GameState.PuzzleModal);
                RefreshBoardStatus();
            }
        }

        public bool SubmitTheory(string suspect, string location, string time)
        {
            selectedSuspect = suspect;
            selectedLocation = location;
            selectedTime = time;
            RefreshBoardStatus();

            if (selectedSuspect == CorrectSuspect && selectedLocation == CorrectLocation && selectedTime == CorrectTime)
            {
                isSolved = true;
                if (boardModal != null) boardModal.SetActive(false);
                if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
                    GameManager.Instance.SetState(GameState.Playing);
                if (hiddenSafeDoor != null) hiddenSafeDoor.localRotation = Quaternion.Euler(0f, -95f, 0f);
                if (safeKey != null) safeKey.SetRevealed(true);
                StageObjectiveHUD.Instance?.SetStepCompleted(1);
                AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                UIManager.Instance?.ShowToast("Case Solved! Hidden Safe opened — collect the Key!", false, 3.5f);
                return true;
            }

            AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
            UIManager.Instance?.ShowToast("Evidence mismatch! Re-examine fingerprints, map & letter.", true, 2.5f);
            return false;
        }

        public string GetNextCrimeHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Collect the Safe Key inside the opened detective wall safe.";
                return "Insert the Safe Key into the final locker keyhole.";
            }
            if (!cataloged.Contains(CorrectSuspect)) return "Inspect the Fingerprints Dossier on the desk to identify Dr. Vance.";
            if (!cataloged.Contains(CorrectLocation)) return "Examine the City Map pinning the Clocktower crime site.";
            if (!cataloged.Contains(CorrectTime)) return "Inspect the Newspaper Cutting showing 11:45 PM.";
            return "Open the Evidence Board and link: Dr. Vance + Clocktower + 11:45 PM.";
        }

        private void RefreshBoardStatus()
        {
            if (statusTxt != null)
                statusTxt.text = $"SUSPECT: {(string.IsNullOrEmpty(selectedSuspect) ? "---" : selectedSuspect)}  |  LOC: {(string.IsNullOrEmpty(selectedLocation) ? "---" : selectedLocation)}  |  TIME: {(string.IsNullOrEmpty(selectedTime) ? "---" : selectedTime)}";
        }

        private void EnsureBoardModal()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            if (c == null) return;
            boardModal = new GameObject("DetectiveBoardModal", typeof(RectTransform), typeof(Image));
            boardModal.transform.SetParent(c.transform, false);
            var rt = boardModal.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(620f, 380f);
            boardModal.GetComponent<Image>().color = new Color(0.11f, 0.09f, 0.07f, 0.96f);

            var tGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(boardModal.transform, false);
            var trt = tGo.GetComponent<RectTransform>(); trt.anchoredPosition = new Vector2(0f, 155f); trt.sizeDelta = new Vector2(560f, 36f);
            var tt = tGo.GetComponent<TextMeshProUGUI>(); tt.text = "EVIDENCE CONNECTION BOARD"; tt.fontSize = 20f; tt.color = Palette.GoldAccent; tt.alignment = TextAlignmentOptions.Center;

            var sGo = new GameObject("Sel", typeof(RectTransform), typeof(TextMeshProUGUI));
            sGo.transform.SetParent(boardModal.transform, false);
            var srt = sGo.GetComponent<RectTransform>(); srt.anchoredPosition = new Vector2(0f, 112f); srt.sizeDelta = new Vector2(580f, 36f);
            statusTxt = sGo.GetComponent<TextMeshProUGUI>(); statusTxt.fontSize = 14f; statusTxt.color = Palette.HoloCyan; statusTxt.alignment = TextAlignmentOptions.Center;

            CreateChoiceBtn(boardModal.transform, "Dr. Vance", new Vector2(-190f, 52f), () => { selectedSuspect = CorrectSuspect; RefreshBoardStatus(); });
            CreateChoiceBtn(boardModal.transform, "Mr. Harlan (Decoy)", new Vector2(-190f, -2f), () => { selectedSuspect = "suspect_harlan"; RefreshBoardStatus(); });

            CreateChoiceBtn(boardModal.transform, "Clocktower", new Vector2(0f, 52f), () => { selectedLocation = CorrectLocation; RefreshBoardStatus(); });
            CreateChoiceBtn(boardModal.transform, "Old Pier (Decoy)", new Vector2(0f, -2f), () => { selectedLocation = "loc_pier"; RefreshBoardStatus(); });

            CreateChoiceBtn(boardModal.transform, "11:45 PM", new Vector2(190f, 52f), () => { selectedTime = CorrectTime; RefreshBoardStatus(); });
            CreateChoiceBtn(boardModal.transform, "03:10 AM (Decoy)", new Vector2(190f, -2f), () => { selectedTime = "time_0310"; RefreshBoardStatus(); });

            CreateActionBtn(boardModal.transform, "CONFIRM LINKS", new Vector2(-95f, -120f), new Color(0.18f, 0.52f, 0.34f, 1f), () => SubmitTheory(selectedSuspect, selectedLocation, selectedTime));
            CreateActionBtn(boardModal.transform, "CLOSE", new Vector2(95f, -120f), new Color(0.45f, 0.2f, 0.2f, 1f), () => { boardModal.SetActive(false); GameManager.Instance?.SetState(GameState.Playing); });
            boardModal.SetActive(false);
        }

        private void CreateChoiceBtn(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject("E_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(170f, 42f);
            go.GetComponent<Image>().color = new Color(0.20f, 0.22f, 0.28f, 1f);
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var txt = tGo.GetComponent<TextMeshProUGUI>(); txt.text = label; txt.fontSize = 13f; txt.color = Palette.IvoryText; txt.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(act);
        }

        private void CreateActionBtn(Transform parent, string label, Vector2 pos, Color bg, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject("A_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(160f, 44f);
            go.GetComponent<Image>().color = bg;
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var txt = tGo.GetComponent<TextMeshProUGUI>(); txt.text = label; txt.fontSize = 15f; txt.color = Palette.IvoryText; txt.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
