using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Interactive flower vase that can be lifted/moved aside to reveal a hidden key underneath.
    /// </summary>
    public class MovableVase : InteractiveObject
    {
        [Header("Vase Puzzle")]
        [SerializeField] private KeyItem hiddenKeyUnderneath;
        [SerializeField] private Vector3 slideOffset = new Vector3(0.32f, 0f, -0.16f);
        [SerializeField] private float liftHeight = 0.24f;
        [SerializeField] private float moveDuration = 0.55f;

        private bool hasMoved;
        private bool isMoving;

        public bool HasMoved => hasMoved;
        public override string ActionLabel => hasMoved ? $"Inspect {objectName}" : $"Move {objectName}";

        public void ConfigureMovableVase(KeyItem hiddenKey, Vector3 offset = default)
        {
            hiddenKeyUnderneath = hiddenKey;
            if (offset != default) slideOffset = offset;
            objectName = "Flower Vase";
            actionLabel = "Move Flower Vase";
            inspectDescription = "A ceramic flower vase resting on the wooden table. Now moved aside.";
            canInspect = true;
            maxInteractDistance = 3.2f;
            inspectOffset = new Vector3(0f, 0.28f, 0.65f);
            if (hiddenKeyUnderneath != null)
            {
                hiddenKeyUnderneath.SetRevealed(false);
            }
        }

        public override void Interact(InteractionManager manager)
        {
            if (isMoving) return;

            if (!hasMoved)
            {
                StartCoroutine(MoveVaseRoutine());
                return;
            }

            base.Interact(manager);
        }

        private IEnumerator MoveVaseRoutine()
        {
            isMoving = true;
            AudioManager.Instance?.PlaySfx(SfxType.Inspect);

            Vector3 startPos = transform.position;
            Vector3 endPos = startPos + slideOffset;
            Quaternion startRot = transform.rotation;
            Quaternion tiltRot = startRot * Quaternion.Euler(0f, 18f, -10f);

            float t = 0f;
            while (t < moveDuration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / moveDuration);
                float smooth = Mathf.SmoothStep(0f, 1f, u);
                float arc = Mathf.Sin(u * Mathf.PI) * liftHeight;

                Vector3 pos = Vector3.Lerp(startPos, endPos, smooth);
                pos.y += arc;
                transform.position = pos;

                float tiltWeight = Mathf.Sin(u * Mathf.PI);
                transform.rotation = Quaternion.Slerp(startRot, tiltRot, tiltWeight);
                yield return null;
            }

            transform.position = endPos;
            transform.rotation = startRot;
            hasMoved = true;
            isMoving = false;
            actionLabel = $"Inspect {objectName}";

            if (hiddenKeyUnderneath != null)
            {
                hiddenKeyUnderneath.SetRevealed(true);
            }

            UIManager.Instance?.ShowToast("You moved the flower vase and revealed a Golden Key!", false);
            UIManager.Instance?.UpdateInteractionPrompt(InteractionManager.Instance?.CurrentTarget);
        }
    }
}
