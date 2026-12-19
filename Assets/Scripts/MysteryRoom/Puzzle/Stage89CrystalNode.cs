using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum CrystalRole { ColorCrystal, ReflectPrism, SoundCrystal }

    public class Stage89CrystalNode : InteractiveObject
    {
        [SerializeField] private Stage89CrystalController controller;
        [SerializeField] private CrystalRole role;
        [SerializeField] private int itemIdx;

        public override string ActionLabel => role switch
        {
            CrystalRole.ColorCrystal => $"Tap {objectName}",
            CrystalRole.ReflectPrism => $"Rotate Prism #{itemIdx + 1}",
            _ => $"Play Crystal Chime #{itemIdx + 1}"
        };

        public void ConfigureCrystalNode(Stage89CrystalController ctrl, CrystalRole r, int idx, string title, string desc)
        {
            controller = ctrl;
            role = r;
            itemIdx = idx;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == CrystalRole.ColorCrystal) controller.TapColorCrystal(itemIdx);
            else if (role == CrystalRole.ReflectPrism) controller.RotatePrism(itemIdx);
            else controller.TapSoundCrystal(itemIdx);
        }
    }
}
