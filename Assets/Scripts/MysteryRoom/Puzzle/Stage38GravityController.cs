using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    public enum GravityDir { Floor = 0, LeftWall = 1, RightWall = 2, Ceiling = 3 }

    public class Stage38GravityController : MonoBehaviour
    {
        public static readonly GravityDir[] RequiredSequence = { GravityDir.LeftWall, GravityDir.Ceiling, GravityDir.RightWall, GravityDir.Floor };
        public const string KeyId = "key_stage38_grav";

        [SerializeField] private Transform gravityCore;
        [SerializeField] private KeyItem rewardKey;

        private GravityDir currentDir = GravityDir.Floor;
        private int stepIndex;
        private bool isSolved;
        private TextMeshProUGUI hudTxt;

        public GravityDir CurrentDir => currentDir;
        public int StepIndex => stepIndex;
        public bool IsSolved => isSolved;

        public void ConfigureGravityPuzzle(Transform coreSphere, KeyItem keyItem)
        {
            gravityCore = coreSphere;
            rewardKey = keyItem;
            if (rewardKey != null) rewardKey.SetRevealed(false);
        }

        private void Start()
        {
            EnsureHud();
            RefreshUi("Switch Gravity: LEFT -> CEILING -> RIGHT -> FLOOR");
        }

        public void SetGravityDirection(int dirInt)
        {
            if (isSolved) return;
            GravityDir next = (GravityDir)Mathf.Clamp(dirInt, 0, 3);
            currentDir = next;

            if (gravityCore != null)
            {
                Vector3 targetLocal = next switch
                {
                    GravityDir.LeftWall => new Vector3(-2.4f, 1.8f, 0f),
                    GravityDir.RightWall => new Vector3(2.4f, 1.8f, 0f),
                    GravityDir.Ceiling => new Vector3(0f, 3.6f, 0f),
                    _ => new Vector3(0f, 0.55f, 0f)
                };
                gravityCore.localPosition = targetLocal;
            }
            AudioManager.Instance?.PlaySfx(SfxType.GravityShift);

            if (next == RequiredSequence[stepIndex])
            {
                stepIndex++;
                StageObjectiveHUD.Instance?.SetStepCompleted(0);
                if (stepIndex >= RequiredSequence.Length)
                {
                    isSolved = true;
                    StageObjectiveHUD.Instance?.SetStepCompleted(1);
                    if (rewardKey != null) rewardKey.SetRevealed(true);
                    AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                    UIManager.Instance?.ShowToast("Gravity Sequence Locked! Collect Key on Final Platform!", false, 3.2f);
                    RefreshUi("DOCKED! Collect Golden Key.");
                }
                else
                {
                    RefreshUi($"Aligned {next} ({stepIndex}/4). Next: {RequiredSequence[stepIndex]}");
                }
            }
            else
            {
                stepIndex = 0;
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Gravity Shift Mismatch! Reset to Step 1.", true, 2.2f);
                RefreshUi("Reset! Sequence: LEFT -> CEILING -> RIGHT -> FLOOR");
            }
        }

        public string GetNextGravityHint()
        {
            if (isSolved)
            {
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(KeyId))
                    return "Pick up the Gravity Core Key from the lowered platform.";
                return "Insert the Gravity Core Key into the locker keyhole.";
            }
            return $"Shift Gravity to {RequiredSequence[Mathf.Clamp(stepIndex, 0, RequiredSequence.Length - 1)]} next.";
        }

        private void RefreshUi(string msg)
        {
            if (hudTxt != null) hudTxt.text = $"GRAVITY: {currentDir} ({stepIndex}/4)\n{msg}";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("GravityHudCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -110f); rt.sizeDelta = new Vector2(680f, 144f);
            card.GetComponent<Image>().color = new Color(0.06f, 0.08f, 0.16f, 0.92f);
            card.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.65f);

            var tGo = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(card.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = new Vector2(0, 0.56f); tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = tGo.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 18f; hudTxt.fontStyle = FontStyles.Bold; hudTxt.color = Palette.HoloCyan; hudTxt.alignment = TextAlignmentOptions.Center;

            CreateBtn(card.transform, "LEFT", new Vector2(-234f, -28f), () => SetGravityDirection((int)GravityDir.LeftWall));
            CreateBtn(card.transform, "CEILING", new Vector2(-78f, -28f), () => SetGravityDirection((int)GravityDir.Ceiling));
            CreateBtn(card.transform, "RIGHT", new Vector2(78f, -28f), () => SetGravityDirection((int)GravityDir.RightWall));
            CreateBtn(card.transform, "FLOOR", new Vector2(234f, -28f), () => SetGravityDirection((int)GravityDir.Floor));
        }

        private void CreateBtn(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction act)
        {
            var go = new GameObject("G_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(146f, 64f);
            go.GetComponent<Image>().color = new Color(0.14f, 0.25f, 0.44f, 1f);
            go.AddComponent<Outline>().effectColor = new Color(Palette.HoloCyan.r, Palette.HoloCyan.g, Palette.HoloCyan.b, 0.65f);
            var tGo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
            tGo.transform.SetParent(go.transform, false);
            var tr = tGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            var txt = tGo.GetComponent<TextMeshProUGUI>(); txt.text = label; txt.fontSize = 19f; txt.fontStyle = FontStyles.Bold; txt.color = Palette.IvoryText; txt.alignment = TextAlignmentOptions.Center;
            go.GetComponent<Button>().onClick.AddListener(act);
        }
    }
}
