using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum PrisonObjectType
    {
        Spoon,
        LooseWallPanel,
        HidingSpot
    }

    public class Stage34GuardPatrol : MonoBehaviour
    {
        [SerializeField] private Stage34PrisonController controller;
        [SerializeField] private Vector3[] waypoints;
        [SerializeField] private float patrolSpeed = 1.6f;
        [SerializeField] private float detectRange = 4.2f;

        private int wpIndex;
        private Transform playerTransform;

        public void ConfigureGuard(Stage34PrisonController ctrl, Vector3[] pts)
        {
            controller = ctrl;
            waypoints = pts;
        }

        private void Start()
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) playerTransform = pc.transform;
        }

        private void Update()
        {
            if (controller == null || (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing))
                return;

            if (waypoints != null && waypoints.Length > 0)
            {
                Vector3 target = waypoints[wpIndex];
                transform.position = Vector3.MoveTowards(transform.position, target, patrolSpeed * Time.deltaTime);
                Vector3 dir = target - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir);
                if (Vector3.Distance(transform.position, target) < 0.2f)
                    wpIndex = (wpIndex + 1) % waypoints.Length;
            }

            if (playerTransform != null)
            {
                float d = Vector3.Distance(transform.position, playerTransform.position);
                bool danger = d < detectRange && !controller.IsPlayerHidden;
                controller.SetGuardDanger(danger);
                if (danger && Vector3.Dot(transform.forward, (playerTransform.position - transform.position).normalized) > 0.35f && d < 2.2f)
                {
                    controller.OnCaughtByGuard();
                }
            }
        }
    }
}
