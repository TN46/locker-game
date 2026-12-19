using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Controls an individual keyhole on a locker, validating the selected inventory key
    /// and playing a smooth key insertion & turn animation.
    /// </summary>
    public class KeyholeController : InteractiveObject
    {
        [Header("Keyhole Configuration")]
        [SerializeField] private string keyholeId = "top_keyhole";
        [SerializeField] private string requiredKeyId = "key_stage1_vase";
        [SerializeField] private LockerController parentLocker;
        [SerializeField] private Transform keyInsertAnchor;
        [SerializeField] private GameObject visualInsertedKeyPrefab;

        private bool isUnlocked;
        private bool isAnimating;

        public string KeyholeId => keyholeId;
        public string RequiredKeyId => requiredKeyId;
        public bool IsUnlocked => isUnlocked;

        public override string ActionLabel => isUnlocked ? $"{objectName} (Unlocked)" : $"Insert Key ({objectName})";

        private void Start()
        {
            int st = StageManager.Instance != null && StageManager.Instance.Config != null ? StageManager.Instance.Config.stageNumber : 0;
            if (st >= 71 && SaveManager.Instance != null && !SaveManager.Instance.IsStageCompleted(st) &&
                SaveManager.Instance.IsKeyholePreviouslyInserted(st, keyholeId))
            {
                isUnlocked = true;
                if (InventoryManager.Instance != null) InventoryManager.Instance.MarkKeyUsed(requiredKeyId);
                ApplyHighlight(Palette.EmeraldSuccess * 0.35f);
                parentLocker?.RefreshKeyholeIndicator(keyholeId, true);
            }
        }

        public bool TryInsertKeyById(string keyId)
        {
            if (isUnlocked || isAnimating) return false;
            InventoryManager inv = InventoryManager.Instance;
            if (inv == null || !inv.HasKey(keyId)) return false;
            KeyData kd = null;
            for (int i = 0; i < inv.CollectedKeys.Count; i++)
                if (inv.CollectedKeys[i].keyId == keyId) { kd = inv.CollectedKeys[i]; break; }
            if (kd == null || kd.isUsed) return false;
            if (kd.keyId != requiredKeyId)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast($"Wrong key! '{kd.displayName}' does not fit {objectName}.", true);
                return false;
            }
            inv.MarkKeyUsed(kd.keyId);
            StartCoroutine(InsertKeyAnimationRoutine(kd));
            return true;
        }

        public void ConfigureKeyhole(string id, string label, string reqKeyId, LockerController locker, Transform insertAnchor, GameObject keyPrefab)
        {
            keyholeId = id;
            objectName = label;
            actionLabel = $"Insert Key ({label})";
            requiredKeyId = reqKeyId;
            parentLocker = locker;
            keyInsertAnchor = insertAnchor;
            visualInsertedKeyPrefab = keyPrefab;
            canInspect = false;
            maxInteractDistance = 3.2f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (isUnlocked)
            {
                UIManager.Instance?.ShowToast($"{objectName} is already unlocked.", false);
                return;
            }
            if (isAnimating) return;

            InventoryManager inv = InventoryManager.Instance;
            if (inv == null || inv.CollectedKeys.Count == 0)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("You haven't found any keys yet! Explore the room.", true);
                return;
            }

            KeyData selected = inv.SelectedKey;
            if (selected == null || selected.isUsed)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast("Select an unused key from your Inventory first.", true);
                return;
            }

            if (selected.keyId != requiredKeyId)
            {
                AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                UIManager.Instance?.ShowToast($"Wrong key! '{selected.displayName}' does not fit the {objectName}.", true);
                return;
            }

            // Correct key!
            inv.MarkKeyUsed(selected.keyId);
            StartCoroutine(InsertKeyAnimationRoutine(selected));
        }

        private IEnumerator InsertKeyAnimationRoutine(KeyData usedKey)
        {
            isAnimating = true;
            AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);

            GameObject keyObj = null;
            if (visualInsertedKeyPrefab != null)
            {
                Transform parent = keyInsertAnchor != null ? keyInsertAnchor : transform;
                keyObj = Instantiate(visualInsertedKeyPrefab, parent);
                // Disable KeyItem/Collider on the decorative inserted copy
                KeyItem ki = keyObj.GetComponent<KeyItem>();
                if (ki != null) Destroy(ki);
                foreach (Collider c in keyObj.GetComponentsInChildren<Collider>()) c.enabled = false;

                foreach (Renderer r in keyObj.GetComponentsInChildren<Renderer>())
                {
                    Material mat = new Material(r.sharedMaterial);
                    mat.color = usedKey.tintColor;
                    r.sharedMaterial = mat;
                }

                // Start slightly pulled back along -Z in anchor space, then slide in and turn 90 degrees
                keyObj.transform.localPosition = new Vector3(0f, 0f, 0.14f);
                keyObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                keyObj.transform.localScale = Vector3.one * 0.9f;

                float t = 0f;
                const float slideDur = 0.35f;
                while (t < slideDur)
                {
                    t += Time.deltaTime;
                    float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / slideDur));
                    keyObj.transform.localPosition = Vector3.Lerp(new Vector3(0f, 0f, 0.14f), new Vector3(0f, 0f, 0.03f), u);
                    yield return null;
                }

                t = 0f;
                const float turnDur = 0.28f;
                while (t < turnDur)
                {
                    t += Time.deltaTime;
                    float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / turnDur));
                    keyObj.transform.localRotation = Quaternion.Euler(0f, 180f, Mathf.Lerp(0f, 90f, u));
                    yield return null;
                }
            }
            else
            {
                yield return new WaitForSeconds(0.45f);
            }

            isUnlocked = true;
            isAnimating = false;
            ApplyHighlight(Palette.EmeraldSuccess * 0.35f);
            int st = StageManager.Instance != null && StageManager.Instance.Config != null ? StageManager.Instance.Config.stageNumber : 0;
            if (st >= 71 && SaveManager.Instance != null) SaveManager.Instance.RecordInsertedKeyhole(st, keyholeId);

            UIManager.Instance?.ShowToast($"{objectName} unlocked with {usedKey.displayName}!", false);
            if (parentLocker != null)
            {
                parentLocker.RefreshKeyholeIndicator(keyholeId, true);
                parentLocker.NotifyKeyholeUnlocked(this);
            }
        }
    }
}
