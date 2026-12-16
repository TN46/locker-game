using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Stage 10 frozen ice block trapping the final Golden Key. Melts only when a lit candle is brought close.
    /// </summary>
    public class IceBlockController : InteractiveObject
    {
        [SerializeField] private CandleController candle;
        [SerializeField] private KeyItem trappedGoldenKey;
        [SerializeField] private float meltProximity = 2.35f;
        [SerializeField] private float meltDuration = 2.4f;

        private bool isMelting;
        private bool isMelted;

        public bool IsMelting => isMelting;
        public bool IsMelted => isMelted;
        public override string ActionLabel => isMelted ? "Melted" : (isMelting ? "Melting Ice..." : "Inspect Ice Block");

        public void ConfigureIceBlock(CandleController candleCtrl, KeyItem goldenKey)
        {
            candle = candleCtrl;
            trappedGoldenKey = goldenKey;
            objectName = "Frozen Ice Block";
            actionLabel = "Inspect Ice Block";
            inspectDescription = "A solid block of ice with a Golden Key frozen inside. Only heat will melt it.";
            canInspect = false;
            maxInteractDistance = 3.4f;
            if (trappedGoldenKey != null)
            {
                trappedGoldenKey.SetRevealed(false);
                // Keep Golden Key visible inside the translucent ice, but keep its collider disabled until melted!
                foreach (Renderer r in trappedGoldenKey.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
                foreach (Collider c in trappedGoldenKey.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            }
        }

        private void Start()
        {
            // KeyItem.Awake disables renderers when startRevealed=false; re-show mesh visibly inside unmelted ice!
            if (!isMelted && trappedGoldenKey != null)
            {
                foreach (Renderer r in trappedGoldenKey.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
                foreach (Collider c in trappedGoldenKey.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            }
        }

        private void Update()
        {
            if (isMelting || isMelted || candle == null) return;
            if (candle.IsLit && candle.IsCarried)
            {
                float dist = Vector3.Distance(candle.transform.position, transform.position);
                if (dist <= meltProximity)
                {
                    StartCoroutine(MeltIceRoutine());
                }
            }
        }

        public override void Interact(InteractionManager manager)
        {
            if (isMelting || isMelted) return;

            if (candle == null || !candle.IsLit)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("The ice is frozen solid. Light the candle first!", true);
                return;
            }

            if (!candle.IsCarried)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Pick up the lit candle and bring it close to melt the ice!", true);
                return;
            }

            StartCoroutine(MeltIceRoutine());
        }

        private IEnumerator MeltIceRoutine()
        {
            isMelting = true;
            AudioManager.Instance?.PlaySfx(SfxType.IceMelt);
            UIManager.Instance?.ShowToast("Melting the ice block...", false);

            Renderer[] rends = GetComponentsInChildren<Renderer>(true);
            Material[] mats = new Material[rends.Length];
            for (int i = 0; i < rends.Length; i++)
            {
                mats[i] = new Material(rends[i].sharedMaterial);
                rends[i].sharedMaterial = mats[i];
            }

            Vector3 startScale = transform.localScale;
            ParticleSystem droplets = CreateMeltDropletParticles();
            float t = 0f;
            while (t < meltDuration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / meltDuration);
                transform.localScale = Vector3.Lerp(startScale, new Vector3(startScale.x * 1.15f, startScale.y * 0.05f, startScale.z * 1.15f), u);
                for (int i = 0; i < mats.Length; i++)
                {
                    Color c = mats[i].color;
                    c.a = Mathf.Lerp(0.55f, 0.04f, u);
                    mats[i].color = c;
                }
                yield return null;
            }

            if (droplets != null) droplets.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            isMelting = false;
            isMelted = true;
            foreach (Collider c in GetComponentsInChildren<Collider>(true)) c.enabled = false;
            for (int i = 0; i < rends.Length; i++) rends[i].enabled = false;

            if (trappedGoldenKey != null)
            {
                trappedGoldenKey.SetRevealed(true);
            }
            UIManager.Instance?.ShowToast("Ice melted! Collect the Golden Key!", false);
        }

        private ParticleSystem CreateMeltDropletParticles()
        {
            GameObject psGo = new GameObject("MeltWaterDroplets");
            psGo.transform.position = transform.position + Vector3.up * 0.25f;
            ParticleSystem ps = psGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 0.75f;
            main.startSpeed = 0.6f;
            main.startSize = 0.035f;
            main.startColor = new Color(0.65f, 0.90f, 1.0f, 0.85f);
            main.gravityModifier = 0.85f;
            var emission = ps.emission;
            emission.rateOverTime = 24f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(0.32f, 0.15f, 0.32f);
            return ps;
        }
    }
}
