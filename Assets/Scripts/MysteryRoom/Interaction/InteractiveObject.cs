using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Reusable base component for all interactive objects in the mystery rooms.
    /// Supports raycast detection, subtle highlight pulse, close inspection, and custom interaction.
    /// </summary>
    public class InteractiveObject : MonoBehaviour
    {
        [Header("Interaction Identity")]
        [SerializeField] protected string objectName = "Object";
        [SerializeField] protected string actionLabel = "Inspect";
        [SerializeField] protected float maxInteractDistance = 3.2f;

        [Header("Inspection")]
        [SerializeField] protected bool canInspect = true;
        [SerializeField] protected Vector3 inspectOffset = new Vector3(0f, 0.35f, 0.75f);
        [TextArea(2, 5)]
        [SerializeField] protected string inspectDescription = "An ordinary room object.";

        private Renderer[] cachedRenderers;
        private MaterialPropertyBlock propBlock;
        private bool isHighlighted;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public string ObjectName => objectName;
        public virtual string ActionLabel => actionLabel;
        public float MaxInteractDistance => maxInteractDistance;
        public bool CanInspect => canInspect;
        public string InspectDescription => inspectDescription;

        protected virtual void Awake()
        {
            cachedRenderers = GetComponentsInChildren<Renderer>(true);
            propBlock = new MaterialPropertyBlock();
        }

        public void ConfigureBasic(string displayName, string label, string description, bool inspectable = true, float distance = 3.2f, Vector3 customInspectOffset = default)
        {
            objectName = displayName;
            actionLabel = label;
            inspectDescription = description;
            canInspect = inspectable;
            maxInteractDistance = distance;
            if (customInspectOffset != default)
            {
                inspectOffset = customInspectOffset;
            }
        }

        public void SetHighlighted(bool highlighted)
        {
            if (isHighlighted == highlighted) return;
            isHighlighted = highlighted;
            ApplyHighlight(highlighted ? new Color(0.24f, 0.18f, 0.06f, 1f) : Color.black);
        }

        protected void ApplyHighlight(Color emission)
        {
            if (cachedRenderers == null) return;
            for (int i = 0; i < cachedRenderers.Length; i++)
            {
                Renderer r = cachedRenderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(propBlock);
                propBlock.SetColor(EmissionColorId, emission);
                r.SetPropertyBlock(propBlock);
            }
        }

        public virtual void GetInspectPose(Transform viewerCamera, out Vector3 worldPos, out Quaternion worldRot)
        {
            Vector3 targetCenter = transform.position;
            Collider col = GetComponentInChildren<Collider>();
            if (col != null) targetCenter = col.bounds.center;

            Vector3 dirToViewer = (viewerCamera.position - targetCenter);
            dirToViewer.y = 0f;
            if (dirToViewer.sqrMagnitude < 0.001f) dirToViewer = transform.forward;
            dirToViewer.Normalize();

            float dist = Mathf.Max(0.45f, inspectOffset.magnitude);
            worldPos = targetCenter + dirToViewer * dist + Vector3.up * inspectOffset.y;
            worldRot = Quaternion.LookRotation((targetCenter - worldPos).normalized, Vector3.up);
        }

        public virtual void Interact(InteractionManager manager)
        {
            if (canInspect)
            {
                manager.BeginInspect(this);
            }
            else if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowToast(inspectDescription);
            }
        }
    }
}
