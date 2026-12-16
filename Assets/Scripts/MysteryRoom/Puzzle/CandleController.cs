using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 10 interactive candle: requires Matchbox from inventory to light, then can be carried to melt the ice block.
    /// </summary>
    public class CandleController : InteractiveObject
    {
        public const string MatchboxItemId = "item_stage10_matchbox";

        [SerializeField] private GameObject flameVisual;
        [SerializeField] private Light flameLight;
        [SerializeField] private Vector3 carryLocalOffset = new Vector3(0.32f, -0.24f, 0.58f);

        private bool isLit;
        private bool isCarried;
        private float flickerPhase;

        public bool IsLit => isLit;
        public bool IsCarried => isCarried;
        public override string ActionLabel => !isLit ? "Light Candle" : (isCarried ? "Carrying Lit Candle" : "Pick Up Lit Candle");

        public void ConfigureCandle(GameObject flameGo, Light pointLight)
        {
            flameVisual = flameGo;
            flameLight = pointLight;
            objectName = "Wax Candle";
            actionLabel = "Light Candle";
            inspectDescription = "An unlit wax candle resting on a brass saucer.";
            canInspect = false;
            maxInteractDistance = 3.2f;
            SetFlameActive(false);
        }

        private void SetFlameActive(bool active)
        {
            if (flameVisual != null) flameVisual.SetActive(active);
            if (flameLight != null) flameLight.enabled = active;
        }

        private void Update()
        {
            if (!isLit) return;
            flickerPhase += Time.deltaTime * 11f;
            float flicker = 1f + 0.14f * Mathf.Sin(flickerPhase) + 0.08f * Mathf.Cos(flickerPhase * 2.3f);
            if (flameLight != null) flameLight.intensity = 2.4f * flicker;
            if (flameVisual != null) flameVisual.transform.localScale = new Vector3(1f, flicker, 1f);
        }

        public override void Interact(InteractionManager manager)
        {
            if (!isLit)
            {
                InventoryManager inv = InventoryManager.Instance;
                if (inv == null || !inv.IsKeyAvailable(MatchboxItemId))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                    UIManager.Instance?.ShowToast("You need a Matchbox to light this candle!", true);
                    return;
                }

                inv.MarkKeyUsed(MatchboxItemId);
                isLit = true;
                SetFlameActive(true);
                AudioManager.Instance?.PlaySfx(SfxType.MatchStrike);
                UIManager.Instance?.ShowToast("Candle lit! Pick it up and bring it near the ice block.", false);
                UIManager.Instance?.UpdateInteractionPrompt(this);
                return;
            }

            if (!isCarried)
            {
                PickUpLitCandle();
            }
        }

        public void PickUpLitCandle()
        {
            if (!isLit || isCarried) return;
            Camera cam = Camera.main;
            if (cam == null) return;

            isCarried = true;
            foreach (Collider c in GetComponentsInChildren<Collider>(true)) c.enabled = false;
            transform.SetParent(cam.transform, false);
            transform.localPosition = carryLocalOffset;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one * 0.85f;
            AudioManager.Instance?.PlaySfx(SfxType.PickupKey);
            UIManager.Instance?.ShowToast("Carrying Lit Candle — approach the Ice Block!", false);
            UIManager.Instance?.UpdateInteractionPrompt(null);
        }
    }
}
