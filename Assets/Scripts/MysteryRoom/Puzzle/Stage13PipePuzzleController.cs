using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage13PipePuzzleController : MonoBehaviour
    {
        [SerializeField] private Stage13Valve[] valves = new Stage13Valve[4];
        [SerializeField] private Transform waterFillVisual;
        [SerializeField] private Renderer flowPipeRenderer;
        [SerializeField] private KeyItem tankGoldenKey;
        [SerializeField] private float fillDuration = 1.6f;

        private bool isFlowing;
        private bool isTankFull;

        public bool IsFlowing => isFlowing;
        public bool IsTankFull => isTankFull;

        public void ConfigurePipeNetwork(Stage13Valve[] v, Transform waterMesh, Renderer pipeRend, KeyItem keyItem)
        {
            valves = v; waterFillVisual = waterMesh; flowPipeRenderer = pipeRend; tankGoldenKey = keyItem;
            if (waterFillVisual != null) waterFillVisual.localScale = new Vector3(1f, 0.02f, 1f);
            if (tankGoldenKey != null) tankGoldenKey.SetRevealed(false);
        }

        public bool AreAllValvesConfigured()
        {
            if (valves == null || valves.Length == 0) return false;
            for (int i = 0; i < valves.Length; i++) if (valves[i] == null || !valves[i].IsOpen) return false;
            return true;
        }

        public void EvaluatePipeNetwork()
        {
            if (!isFlowing && !isTankFull && AreAllValvesConfigured()) StartCoroutine(FillWaterTankRoutine());
        }

        private IEnumerator FillWaterTankRoutine()
        {
            isFlowing = true;
            AudioManager.Instance?.PlaySfx(SfxType.WaterFlow);
            UIManager.Instance?.ShowToast("Pipe path complete! Filling water tank...", false, 2.5f);
            if (flowPipeRenderer != null) flowPipeRenderer.material.color = Palette.WaterBlue;

            float t = 0f;
            while (t < fillDuration)
            {
                t += Time.deltaTime;
                if (waterFillVisual != null)
                    waterFillVisual.localScale = new Vector3(1f, Mathf.Lerp(0.02f, 1f, Mathf.Clamp01(t / fillDuration)), 1f);
                yield return null;
            }
            isFlowing = false; isTankFull = true;
            if (tankGoldenKey != null) tankGoldenKey.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Tank full! Collect the Golden Key!", false, 3.5f);
        }

        public string GetNextValveHint()
        {
            for (int i = 0; i < valves.Length; i++)
                if (valves[i] != null && !valves[i].IsOpen) return $"Inspect and turn Water Valve {valves[i].ValveIndex} to OPEN to route water forward.";
            if (isFlowing) return "Water is flowing — wait until the transparent tank fills completely.";
            if (isTankFull) return "The Golden Key is floating at the water tank! Collect it now.";
            return "Configure the valves cleanly from source to container.";
        }
    }
}
