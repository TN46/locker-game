using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 9 workbench electrical wire puzzle (must connect Green -> Red -> Blue to activate keypad & reveal clue 2468).
    /// </summary>
    public class WirePuzzleController : InteractiveObject
    {
        public static readonly string[] RequiredOrder = { "Green", "Red", "Blue" };

        [Header("Puzzle Wiring")]
        [SerializeField] private PasswordLockController linkedKeypad;
        [SerializeField] private GameObject hiddenCluePaper;
        [SerializeField] private Renderer batteryLedRenderer;
        [SerializeField] private Renderer[] wireRenderers = new Renderer[3];

        private readonly List<string> connectedSequence = new List<string>();
        private bool isPowerActivated;

        public bool IsPowerActivated => isPowerActivated;
        public IReadOnlyList<string> ConnectedSequence => connectedSequence;
        public override string ActionLabel => isPowerActivated ? "Power Activated (Inspect)" : "Connect Wires";

        public void ConfigureWirePuzzle(PasswordLockController keypad, GameObject cluePaper, Renderer ledRenderer, Renderer[] wires)
        {
            linkedKeypad = keypad;
            hiddenCluePaper = cluePaper;
            batteryLedRenderer = ledRenderer;
            wireRenderers = wires;
            objectName = "Electrical Workbench";
            actionLabel = "Connect Wires";
            inspectDescription = "Connect the three colored wires to the terminals in the right order to power the locker.";
            canInspect = false;
            maxInteractDistance = 3.4f;

            if (linkedKeypad != null) linkedKeypad.SetKeypadEnabled(false);
            SetClueVisible(false);
            UpdateWireVisuals();
        }

        private void SetClueVisible(bool visible)
        {
            if (hiddenCluePaper == null) return;
            foreach (Renderer r in hiddenCluePaper.GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
            foreach (Collider c in hiddenCluePaper.GetComponentsInChildren<Collider>(true)) c.enabled = visible;
            foreach (TextMeshPro t in hiddenCluePaper.GetComponentsInChildren<TextMeshPro>(true)) t.enabled = visible;
        }

        public override void Interact(InteractionManager manager)
        {
            if (isPowerActivated)
            {
                UIManager.Instance?.ShowToast("POWER ACTIVATED! Inspect the clue paper on the bench.", false);
                return;
            }
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.WirePuzzle);
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);
            UIManager.Instance?.ShowWirePuzzlePanel(this);
        }

        public bool TryConnectWire(string colorName, out string feedback, out bool wrongOrder)
        {
            wrongOrder = false;
            if (isPowerActivated)
            {
                feedback = "POWER ACTIVATED!";
                return true;
            }
            if (connectedSequence.Contains(colorName))
            {
                feedback = $"{colorName} wire is already connected.";
                return false;
            }

            int step = connectedSequence.Count;
            if (step >= RequiredOrder.Length || RequiredOrder[step] != colorName)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                wrongOrder = true;
                feedback = "Wrong Connection! Try Again.";
                return false;
            }

            connectedSequence.Add(colorName);
            AudioManager.Instance?.PlaySfx(SfxType.WireConnect);
            UpdateWireVisuals();

            if (connectedSequence.Count == RequiredOrder.Length)
            {
                ActivatePower();
                feedback = "POWER ACTIVATED!";
                return true;
            }

            feedback = $"Connected Terminal {connectedSequence.Count}: {colorName}";
            return true;
        }

        public void ResetConnections()
        {
            if (isPowerActivated) return;
            connectedSequence.Clear();
            UpdateWireVisuals();
        }

        private void ActivatePower()
        {
            isPowerActivated = true;
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            if (linkedKeypad != null) linkedKeypad.SetKeypadEnabled(true);
            SetClueVisible(true);
            UpdateWireVisuals();
            UIManager.Instance?.ShowToast("POWER ACTIVATED! Keypad enabled & clue revealed.", false, 4.0f);
        }

        private void UpdateWireVisuals()
        {
            Color[] colors = { Palette.WireGreen, Palette.WireRed, Palette.WireBlue };
            for (int i = 0; i < wireRenderers.Length && i < 3; i++)
            {
                if (wireRenderers[i] == null) continue;
                bool active = i < connectedSequence.Count;
                Material m = wireRenderers[i].material;
                m.color = active ? colors[i] : colors[i] * 0.45f;
                if (active)
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", colors[i] * 0.65f);
                }
                else
                {
                    m.SetColor("_EmissionColor", Color.black);
                }
            }

            if (batteryLedRenderer != null)
            {
                Material ledMat = batteryLedRenderer.material;
                ledMat.color = isPowerActivated ? Palette.EmeraldSuccess : Palette.CrimsonAlert;
                ledMat.EnableKeyword("_EMISSION");
                ledMat.SetColor("_EmissionColor", (isPowerActivated ? Palette.EmeraldSuccess : Palette.CrimsonAlert) * 0.9f);
            }
        }
    }
}
