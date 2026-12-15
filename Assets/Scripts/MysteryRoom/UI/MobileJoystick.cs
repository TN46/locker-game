using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Touch and pointer virtual joystick for mobile movement (Android / iOS / Editor).
    /// </summary>
    public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleRange = 55f;

        private Canvas parentCanvas;
        private Camera uiCamera;

        public Vector2 InputVector { get; private set; }
        public bool IsActive { get; private set; }

        private void Awake()
        {
            if (background == null) background = GetComponent<RectTransform>();
            parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                uiCamera = parentCanvas.worldCamera;
            }
        }

        public void BindParts(RectTransform bg, RectTransform knob, float range = 55f)
        {
            background = bg;
            handle = knob;
            handleRange = range;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsActive = true;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, uiCamera, out Vector2 localPoint))
            {
                Vector2 halfSize = background.sizeDelta * 0.5f;
                float radius = Mathf.Max(10f, Mathf.Min(halfSize.x, halfSize.y));
                Vector2 normalized = localPoint / radius;
                if (normalized.sqrMagnitude > 1f) normalized.Normalize();

                InputVector = normalized;
                if (handle != null)
                {
                    handle.anchoredPosition = normalized * handleRange;
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetJoystick();
        }

        private void OnDisable()
        {
            ResetJoystick();
        }

        public void ResetJoystick()
        {
            IsActive = false;
            InputVector = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }
}
