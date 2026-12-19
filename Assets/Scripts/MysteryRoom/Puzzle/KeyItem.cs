using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Represents a hidden key placed in the 3D scene. Must be discovered and collected manually.
    /// </summary>
    public class KeyItem : InteractiveObject
    {
        [Header("Key Definition")]
        [SerializeField] private string keyId = "key_stage1_vase";
        [SerializeField] private Sprite keyIcon;
        [SerializeField] private Color keyTint = Color.white;
        [SerializeField] private bool gentleGlint = true;
        [SerializeField] private bool isRevealed = true;
        [SerializeField] private string pickupNotification = "";

        private bool collected;
        private float glintPhase;

        public string KeyId => keyId;
        public bool IsRevealed => isRevealed;
        public override string ActionLabel => isRevealed ? $"Pick Up {objectName}" : "";

        protected override void Awake()
        {
            base.Awake();
            ApplyVisibility(isRevealed);
        }

        private void Start()
        {
            int st = StageManager.Instance != null && StageManager.Instance.Config != null ? StageManager.Instance.Config.stageNumber : 0;
            if (st >= 71 && SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(st) &&
                SaveManager.Instance.IsKeyPreviouslyCollected(st, keyId))
            {
                collected = true;
                if (InventoryManager.Instance != null && !InventoryManager.Instance.HasKey(keyId))
                {
                    InventoryManager.Instance.AddKey(new KeyData
                    {
                        keyId = keyId,
                        displayName = objectName,
                        description = inspectDescription,
                        icon = keyIcon,
                        tintColor = keyTint,
                        isUsed = SaveManager.Instance.IsKeyholePreviouslyInserted(st, keyId)
                    });
                }
                ApplyVisibility(false);
                gameObject.SetActive(false);
            }
        }

        public void ConfigureKey(string id, string displayName, string description, Sprite icon, Color tint,
            float interactDist = 3.2f, bool startRevealed = true, string customToast = "")
        {
            keyId = id;
            objectName = displayName;
            actionLabel = $"Pick Up {displayName}";
            inspectDescription = description;
            keyIcon = icon;
            keyTint = tint;
            canInspect = false;
            maxInteractDistance = interactDist;
            pickupNotification = customToast;
            SetRevealed(startRevealed);
        }

        public void SetRevealed(bool revealed)
        {
            isRevealed = revealed;
            ApplyVisibility(revealed);
        }

        private void ApplyVisibility(bool visible)
        {
            bool enable = visible && !collected;
            foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = enable;
            }
            foreach (Collider c in GetComponentsInChildren<Collider>(true))
            {
                c.enabled = enable;
            }
        }

        private void Update()
        {
            if (collected || !isRevealed || !gentleGlint) return;
            glintPhase += Time.deltaTime * 2.2f;
            float pulse = 0.04f + 0.06f * (0.5f + 0.5f * Mathf.Sin(glintPhase));
            ApplyHighlight(keyTint * pulse);
        }

        public override void Interact(InteractionManager manager)
        {
            if (!isRevealed || collected) return;
            if (InventoryManager.Instance == null) return;

            KeyData data = new KeyData
            {
                keyId = keyId,
                displayName = objectName,
                description = inspectDescription,
                icon = keyIcon,
                tintColor = keyTint,
                isUsed = false
            };

            if (InventoryManager.Instance.AddKey(data))
            {
                collected = true;
                int st = StageManager.Instance != null && StageManager.Instance.Config != null ? StageManager.Instance.Config.stageNumber : 0;
                if (st >= 71 && SaveManager.Instance != null) SaveManager.Instance.RecordCollectedKey(st, keyId);
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(SfxType.PickupKey);
                if (UIManager.Instance != null)
                {
                    string msg = string.IsNullOrEmpty(pickupNotification) ? $"Collected: {objectName}" : pickupNotification;
                    UIManager.Instance.ShowToast(msg, false);
                }
                StartCoroutine(PickupAnimationRoutine());
            }
        }

        private IEnumerator PickupAnimationRoutine()
        {
            Collider[] cols = GetComponentsInChildren<Collider>();
            for (int i = 0; i < cols.Length; i++) cols[i].enabled = false;

            Vector3 startPos = transform.position;
            Vector3 startScale = transform.localScale;
            float t = 0f;
            const float dur = 0.25f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                transform.position = startPos + Vector3.up * (0.25f * u);
                transform.Rotate(Vector3.up, 360f * Time.deltaTime, Space.World);
                transform.localScale = startScale * (1f - u * 0.85f);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
