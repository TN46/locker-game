using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 16 interactive Piano (C D E F G A B) validating melody C -> E -> G -> C
    /// before sliding open the secret drawer with the Golden Locker Key.
    /// </summary>
    public class Stage16PianoController : InteractiveObject
    {
        public static readonly string[] RequiredSequence = { "C", "E", "G", "C" };
        private static readonly (string note, float freq)[] Notes =
        {
            ("C", 261.63f), ("D", 293.66f), ("E", 329.63f),
            ("F", 349.23f), ("G", 392.00f), ("A", 440.00f), ("B", 493.88f)
        };

        [SerializeField] private Transform secretDrawer;
        [SerializeField] private KeyItem drawerKey;

        private readonly List<string> enteredNotes = new List<string>();
        private bool isSolved;
        private bool hasInspectedSheet;
        private GameObject pianoModal;
        private TextMeshProUGUI statusText;
        private TextMeshProUGUI sequenceText;

        public bool IsSolved => isSolved;
        public bool HasInspectedSheet => hasInspectedSheet;
        public IReadOnlyList<string> EnteredNotes => enteredNotes;
        public override string ActionLabel => isSolved ? "Piano (Melody Played)" : "Play Piano";

        public void ConfigurePiano(Transform drawer, KeyItem keyItem)
        {
            secretDrawer = drawer;
            drawerKey = keyItem;
            objectName = "Grand Piano";
            canInspect = false;
            maxInteractDistance = 3.8f;
            if (drawerKey != null) drawerKey.SetRevealed(false);
        }

        public void MarkSheetInspected()
        {
            hasInspectedSheet = true;
        }

        public bool PressNote(string noteName, out string feedback)
        {
            feedback = "";
            if (isSolved)
            {
                feedback = "Melody already played!";
                return true;
            }

            PlayNoteTone(noteName);
            int idx = enteredNotes.Count;
            if (idx >= RequiredSequence.Length || RequiredSequence[idx] != noteName)
            {
                enteredNotes.Clear();
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                feedback = "Wrong Sequence! Try Again.";
                RefreshModal(feedback, Palette.CrimsonAlert);
                UIManager.Instance?.ShowToast(feedback, true, 2.2f);
                return false;
            }

            enteredNotes.Add(noteName);
            if (enteredNotes.Count == RequiredSequence.Length)
            {
                isSolved = true;
                feedback = "Melody Complete! Secret drawer opened!";
                RefreshModal(feedback, Palette.EmeraldSuccess);
                CloseModal();
                StartCoroutine(PlayMelodyAndOpenDrawerRoutine());
                return true;
            }

            feedback = $"Note {noteName} accepted ({enteredNotes.Count}/{RequiredSequence.Length})";
            RefreshModal(feedback, Palette.BrassHighlight);
            return true;
        }

        private static void PlayNoteTone(string noteName)
        {
            for (int i = 0; i < Notes.Length; i++)
            {
                if (Notes[i].note == noteName)
                {
                    AudioManager.Instance?.PlayFrequency(Notes[i].freq, 0.28f, 0.42f);
                    return;
                }
            }
        }

        private IEnumerator PlayMelodyAndOpenDrawerRoutine()
        {
            float[] freqs = { 261.63f, 329.63f, 392.00f, 523.25f };
            for (int i = 0; i < freqs.Length; i++)
            {
                AudioManager.Instance?.PlayFrequency(freqs[i], 0.22f, 0.35f);
                yield return new WaitForSeconds(0.14f);
            }

            AudioManager.Instance?.PlaySfx(SfxType.SlideDoor);
            UIManager.Instance?.ShowToast("The secret drawer unlocked!", false, 3.2f);
            if (secretDrawer != null)
            {
                Vector3 src = secretDrawer.localPosition;
                Vector3 dst = src + new Vector3(0f, 0f, 0.34f);
                float t = 0f;
                while (t < 0.7f)
                {
                    t += Time.deltaTime;
                    secretDrawer.localPosition = Vector3.Lerp(src, dst, Mathf.SmoothStep(0f, 1f, t / 0.7f));
                    yield return null;
                }
            }

            if (drawerKey != null) drawerKey.SetRevealed(true);
        }

        public string GetNextMusicHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey("key_stage16_music"))
                    return "Collect the Golden Key inside the opened secret drawer.";
                return "Use the Golden Key to unlock the Stage 16 locker.";
            }
            if (!hasInspectedSheet && enteredNotes.Count == 0)
                return "Inspect the music note sheet near the piano first to learn the required melody.";
            string nextNote = RequiredSequence[Mathf.Clamp(enteredNotes.Count, 0, RequiredSequence.Length - 1)];
            return $"Press piano key '{nextNote}' next in the sequence.";
        }

        public override void Interact(InteractionManager manager)
        {
            if (isSolved)
            {
                UIManager.Instance?.ShowToast("Check the opened secret drawer for the Golden Key.", false);
                return;
            }
            OpenModal();
        }

        public void OpenModal()
        {
            EnsureModal();
            pianoModal.SetActive(true);
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.PuzzleModal);
            RefreshModal("Play the 4-note melody from the music sheet.", Palette.PewterText);
        }

        public void CloseModal()
        {
            if (pianoModal != null) pianoModal.SetActive(false);
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.PuzzleModal)
            {
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        private void RefreshModal(string msg, Color col)
        {
            if (statusText != null) { statusText.text = msg; statusText.color = col; }
            if (sequenceText != null)
            {
                sequenceText.text = enteredNotes.Count == 0 ? "Notes: —" : "Notes: " + string.Join(" → ", enteredNotes);
            }
        }

        private void EnsureModal()
        {
            if (pianoModal != null) return;
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            pianoModal = new GameObject("Stage16PianoPanel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            pianoModal.transform.SetParent(canvas.transform, false);
            var rt = pianoModal.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            pianoModal.GetComponent<UnityEngine.UI.Image>().color = Palette.ScrimOverlay;

            var card = new GameObject("Card", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(pianoModal.transform, false);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(880f, 440f);
            card.GetComponent<UnityEngine.UI.Image>().color = Palette.CharcoalCard;

            sequenceText = CreateText(card.transform, "Notes: —", 24f, Palette.BrassAccent, new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.92f));
            statusText = CreateText(card.transform, "Play the 4-note melody", 20f, Palette.PewterText, new Vector2(0.06f, 0.65f), new Vector2(0.94f, 0.78f));

            for (int i = 0; i < Notes.Length; i++)
            {
                string n = Notes[i].note;
                var keyGo = new GameObject($"Key_{n}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
                keyGo.transform.SetParent(card.transform, false);
                var kRt = keyGo.GetComponent<RectTransform>();
                kRt.anchoredPosition = new Vector2((i - 3) * 114f, -14f);
                kRt.sizeDelta = new Vector2(98f, 190f);
                keyGo.GetComponent<UnityEngine.UI.Image>().color = Palette.IvoryText;

                var kLbl = CreateText(keyGo.transform, n, 28f, Palette.ObsidianBg, Vector2.zero, Vector2.one);
                kLbl.alignment = TextAlignmentOptions.Bottom;
                kLbl.rectTransform.offsetMin = new Vector2(0f, 14f);

                keyGo.GetComponent<Button>().onClick.AddListener(() => PressNote(n, out _));
            }

            var clGo = new GameObject("CloseBtn", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            clGo.transform.SetParent(card.transform, false);
            clGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -168f);
            clGo.GetComponent<RectTransform>().sizeDelta = new Vector2(220f, 52f);
            clGo.GetComponent<UnityEngine.UI.Image>().color = Palette.SlateSurface;
            CreateText(clGo.transform, "CLOSE", 21f, Palette.IvoryText, Vector2.zero, Vector2.one);
            clGo.GetComponent<Button>().onClick.AddListener(CloseModal);
        }

        private static TextMeshProUGUI CreateText(Transform p, string txt, float size, Color col, Vector2 aMin, Vector2 aMax)
        {
            var go = new GameObject("Txt", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(p, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = txt; tmp.fontSize = size; tmp.color = col; tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }
    }
}
