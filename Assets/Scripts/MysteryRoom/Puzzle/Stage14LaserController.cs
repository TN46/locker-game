using System.Collections.Generic;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage14LaserController : MonoBehaviour
    {
        [SerializeField] private Transform emitterOrigin;
        [SerializeField] private Stage14Mirror[] mirrors = new Stage14Mirror[4];
        [SerializeField] private Collider receiverCollider;
        [SerializeField] private Renderer receiverLedRenderer;
        [SerializeField] private LockerController electronicLocker;
        [SerializeField] private LineRenderer beamLine;

        private bool isLaserOn;
        private bool isReceiverActivated;
        private int highestMirrorHit;

        public bool IsLaserOn => isLaserOn;
        public bool IsReceiverActivated => isReceiverActivated;
        public int HighestMirrorHit => highestMirrorHit;

        public void ConfigureLaser(Transform origin, Stage14Mirror[] m, Collider rxCol, Renderer rxLed, LockerController locker, LineRenderer lr)
        {
            emitterOrigin = origin; mirrors = m; receiverCollider = rxCol; receiverLedRenderer = rxLed;
            electronicLocker = locker; beamLine = lr;
            electronicLocker?.ConfigureExternalLock("Electronic lock offline! Align all 4 laser mirrors into the receiver.");
            if (beamLine != null) beamLine.enabled = false;
            UpdateReceiverVisual(false);
        }

        public void SetLaserOn(bool on)
        {
            isLaserOn = on;
            if (on) AudioManager.Instance?.PlaySfx(SfxType.LaserBeam);
            RecalculateBeam();
        }

        public void RecalculateBeam()
        {
            if (beamLine == null || emitterOrigin == null) return;
            if (!isLaserOn) { beamLine.enabled = false; highestMirrorHit = 0; return; }

            Physics.SyncTransforms();
            beamLine.enabled = true;
            List<Vector3> pts = new List<Vector3> { emitterOrigin.position };
            Vector3 pos = emitterOrigin.position;
            Vector3 dir = emitterOrigin.forward;

            int mirrorsReached = 0;
            bool hitReceiver = false;

            for (int step = 0; step < 6; step++)
            {
                if (Physics.Raycast(pos, dir, out RaycastHit hit, 14f, ~0, QueryTriggerInteraction.Collide))
                {
                    pts.Add(hit.point);
                    if (receiverCollider != null && hit.collider == receiverCollider && mirrorsReached >= 4) { hitReceiver = true; break; }

                    Stage14Mirror hitMirror = hit.collider.GetComponentInParent<Stage14Mirror>();
                    if (hitMirror != null && hitMirror.MirrorIndex == mirrorsReached + 1)
                    {
                        mirrorsReached++;
                        Vector3 normal = hitMirror.transform.forward;
                        normal.y = 0f; normal.Normalize();
                        dir = Vector3.Reflect(dir, normal);
                        dir.y = 0f; dir.Normalize();
                        pos = hit.point + dir * 0.04f;
                        continue;
                    }
                    break;
                }
                else { pts.Add(pos + dir * 12f); break; }
            }

            highestMirrorHit = mirrorsReached;
            beamLine.positionCount = pts.Count;
            beamLine.SetPositions(pts.ToArray());

            if (hitReceiver && !isReceiverActivated)
            {
                isReceiverActivated = true;
                UpdateReceiverVisual(true);
                electronicLocker?.SetExternalMechanismSolved(true);
                AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                UIManager.Instance?.ShowToast("Laser reached receiver! Electronic Locker UNLOCKED!", false, 3.8f);
            }
        }

        private void UpdateReceiverVisual(bool active)
        {
            if (receiverLedRenderer == null) return;
            Material m = receiverLedRenderer.material;
            Color c = active ? Palette.EmeraldSuccess : Palette.CrimsonAlert;
            m.color = c; m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * 0.9f);
        }

        public string GetNextLaserHint()
        {
            if (!isLaserOn) return "Switch ON the Laser Source emitter first.";
            if (isReceiverActivated) return "Laser receiver is active! Interact with the Electronic Locker to open it.";
            int nextMirror = Mathf.Clamp(highestMirrorHit + 1, 1, 4);
            Stage14Mirror m = (mirrors != null && nextMirror - 1 < mirrors.Length) ? mirrors[nextMirror - 1] : null;
            int goalDeg = m != null ? Mathf.RoundToInt(m.TargetYawDegrees) : 0;
            return $"Adjust Mirror {nextMirror} toward {goalDeg}° to bounce the beam to the next target.";
        }
    }
}
