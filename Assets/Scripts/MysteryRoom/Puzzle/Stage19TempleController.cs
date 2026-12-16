using System.Collections;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage19TempleController : MonoBehaviour
    {
        [SerializeField] private Stage19SymbolWheel[] wheels = new Stage19SymbolWheel[3];
        [SerializeField] private Transform stoneDoor;
        [SerializeField] private LockerController secretLocker;

        private bool isDoorOpened;
        public bool IsDoorOpened => isDoorOpened;

        public void ConfigureTemple(Stage19SymbolWheel[] w, Transform door, LockerController locker)
        {
            wheels = w; stoneDoor = door; secretLocker = locker;
            secretLocker?.ConfigureExternalLock("Solve the three stone symbol wheels to open this ancient room!");
        }

        public void EvaluateWheels()
        {
            if (isDoorOpened || wheels == null || wheels.Length < 3) return;
            if (wheels[0].CurrentSymbol == TempleSymbol.Moon &&
                wheels[1].CurrentSymbol == TempleSymbol.Sun &&
                wheels[2].CurrentSymbol == TempleSymbol.Eye)
            {
                isDoorOpened = true;
                StartCoroutine(SlideOpenStoneDoorRoutine());
            }
        }

        private IEnumerator SlideOpenStoneDoorRoutine()
        {
            AudioManager.Instance?.PlaySfx(SfxType.SlideDoor);
            UIManager.Instance?.ShowToast("The ancient stone door is sliding open!", false, 3.2f);
            if (stoneDoor != null)
            {
                Vector3 src = stoneDoor.position; Vector3 dst = src + new Vector3(1.85f, 0f, 0f);
                float t = 0f;
                while (t < 1.1f) { t += Time.deltaTime; stoneDoor.position = Vector3.Lerp(src, dst, Mathf.SmoothStep(0f, 1f, t / 1.1f)); yield return null; }
                foreach (Collider c in stoneDoor.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            }
            if (secretLocker != null) secretLocker.SetExternalMechanismSolved(true);
        }

        public string GetNextTempleHint()
        {
            if (isDoorOpened) return "Enter the revealed stone room and interact with the locker inside!";
            if (wheels == null || wheels.Length < 3) return "Inspect the ancient stone tablet.";
            if (wheels[0].CurrentSymbol != TempleSymbol.Moon) return "Set the FIRST stone wheel to MOON (\"Under the Moon...\").";
            if (wheels[1].CurrentSymbol != TempleSymbol.Sun) return "First wheel is right! Set the SECOND stone wheel to SUN (\"...the Sun shall rise.\").";
            if (wheels[2].CurrentSymbol != TempleSymbol.Eye) return "Almost there! Set the THIRD stone wheel to EYE.";
            return "The stone door is opening — check the locker room behind it!";
        }
    }
}
