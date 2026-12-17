using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public class Stage26SoundDetectiveController : MonoBehaviour
    {
        public static readonly int[] Round1Sequence = { 0, 2, 1 };
        public static readonly int[] Round2Sequence = { 3, 1, 0, 2, 3 };
        private static readonly float[] SpeakerFreqs = { 261.63f, 329.63f, 392.00f, 523.25f };

        [SerializeField] private Stage26SpeakerPad[] speakers = new Stage26SpeakerPad[4];
        [SerializeField] private Transform drawerPivot;
        [SerializeField] private KeyItem rewardKey;

        private int currentRound = 1; // 1 -> 2 -> solved
        private int stepIndex;
        private bool isSolved;
        private bool hasListened;
        private TextMeshProUGUI hudTxt;

        public int CurrentRound => currentRound;
        public int StepIndex => stepIndex;
        public bool IsSolved => isSolved;

        public void ConfigureSoundPuzzle(Stage26SpeakerPad[] speakerArr, Transform drawer, KeyItem keyItem)
        {
            speakers = speakerArr;
            drawerPivot = drawer;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Press PLAY CLUE or listen to Round 1.");
        }

        public void PlayRecording()
        {
            hasListened = true;
            int[] seq = currentRound == 1 ? Round1Sequence : Round2Sequence;
            StartCoroutine(PlaybackRoutine(seq));
            RefreshUi($"Playing Round {currentRound} Sequence ({seq.Length} tones)...");
        }

        private IEnumerator PlaybackRoutine(int[] seq)
        {
            for (int i = 0; i < seq.Length; i++)
            {
                int idx = seq[i];
                AudioManager.Instance?.PlayFrequency(SpeakerFreqs[idx], 0.28f, 0.45f);
                if (idx < speakers.Length && speakers[idx] != null)
                    speakers[idx].FlashLed(Palette.HoloCyan);
                yield return new WaitForSeconds(0.38f);
                if (idx < speakers.Length && speakers[idx] != null)
                    speakers[idx].FlashLed(Palette.MutedSlate);
                yield return new WaitForSeconds(0.08f);
            }
        }

        public void PressSpeaker(int idx)
        {
            if (isSolved || idx < 0 || idx >= 4) return;
            AudioManager.Instance?.PlayFrequency(SpeakerFreqs[idx], 0.22f, 0.45f);
            if (idx < speakers.Length && speakers[idx] != null)
                StartCoroutine(PulseSpeakerRoutine(speakers[idx]));

            int[] target = currentRound == 1 ? Round1Sequence : Round2Sequence;
            if (target[stepIndex] == idx)
            {
                stepIndex++;
                if (stepIndex >= target.Length)
                {
                    if (currentRound == 1)
                    {
                        currentRound = 2;
                        stepIndex = 0;
                        StageObjectiveHUD.Instance?.SetStepCompleted(0);
                        AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                        UIManager.Instance?.ShowToast("Round 1 Matched! Round 2 unlocked (5 tones)!", false, 3.0f);
                        RefreshUi("Round 2: Play Recording or input 5-note sequence!");
                    }
                    else
                    {
                        isSolved = true;
                        StageObjectiveHUD.Instance?.SetStepCompleted(1);
                        if (drawerPivot != null) drawerPivot.localPosition += new Vector3(0f, 0f, -0.45f);
                        if (rewardKey != null) rewardKey.SetRevealed(true);
                        AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
                        UIManager.Instance?.ShowToast("Sound Sequence Complete! Music Drawer opened!", false, 3.2f);
                        RefreshUi("SOLVED! Collect Key from Drawer.");
                    }
                }
                else
                {
                    RefreshUi($"Round {currentRound}: Tone {stepIndex}/{target.Length} OK");
                }
            }
            else
            {
                stepIndex = 0;
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Wrong Speaker Tone! Sequence Reset.", true, 2.2f);
                RefreshUi($"Round {currentRound} Reset: 0/{target.Length}");
            }
        }

        private IEnumerator PulseSpeakerRoutine(Stage26SpeakerPad pad)
        {
            pad.FlashLed(Palette.GoldAccent);
            yield return new WaitForSeconds(0.25f);
            pad.FlashLed(Palette.MutedSlate);
        }

        public string GetNextSoundHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey("key_stage26_sound"))
                    return "Collect the Golden Tuning Key from the opened drawer.";
                return "Insert the Golden Tuning Key into the locker keyhole.";
            }
            if (!hasListened) return "Interact with the Reel Tape Recorder or HUD Play button to hear Round 1.";
            int[] target = currentRound == 1 ? Round1Sequence : Round2Sequence;
            return $"Round {currentRound}: Next speaker to press is Speaker #{target[Mathf.Clamp(stepIndex, 0, target.Length - 1)] + 1}.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"SOUND DETECTIVE — R{currentRound}/2\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;

            var card = new GameObject("SoundDetectiveCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -110f); rt.sizeDelta = new Vector2(600f, 134f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.08f, 0.13f, 0.92f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.55f);

            var tGo = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>();
            tr.anchorMin = new Vector2(0f, 0.56f); tr.anchorMax = new Vector2(1f, 1f);
            tr.offsetMin = new Vector2(8f, 2f); tr.offsetMax = new Vector2(-8f, -4f);
            hudTxt = tGo.GetComponent<TextMeshProUGUI>();
            hudTxt.fontSize = 18f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.IvoryText; hudTxt.alignment = TextAlignmentOptions.Center;

            CreateMiniBtn(card.transform, "PLAY", new Vector2(-230f, -26f), new Color(0.20f, 0.36f, 0.55f, 1f), PlayRecording);
            for (int i = 0; i < 4; i++)
            {
                int cap = i;
                CreateMiniBtn(card.transform, $"S{i + 1}", new Vector2(-82f + i * 102f, -26f), new Color(0.24f, 0.18f, 0.36f, 1f), () => PressSpeaker(cap));
            }
        }

        private void CreateMiniBtn(Transform parent, string label, Vector2 pos, Color bg, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject("Btn_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(92f, 56f);
            go.GetComponent<Image>().color = bg;
            go.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.65f);
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var txt = tGo.GetComponent<TextMeshProUGUI>(); txt.text = label; txt.fontSize = 19f; txt.fontStyle = FontStyles.Bold; txt.color = Palette.IvoryText; txt.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
