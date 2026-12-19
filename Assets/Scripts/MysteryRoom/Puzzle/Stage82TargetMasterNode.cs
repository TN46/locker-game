using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum TargetMasterRole { SymbolTarget, MathTarget, LaserMirror }

    public class Stage82TargetMasterNode : InteractiveObject
    {
        [SerializeField] private Stage82TargetMasterController controller;
        [SerializeField] private TargetMasterRole role;
        [SerializeField] private int paramVal;

        public override string ActionLabel => role switch
        {
            TargetMasterRole.SymbolTarget => $"Shoot Symbol: {objectName}",
            TargetMasterRole.MathTarget => $"Shoot Math Target #{paramVal}",
            _ => $"Rotate Laser Mirror #{paramVal + 1}"
        };

        public void ConfigureTargetNode(Stage82TargetMasterController ctrl, TargetMasterRole r, int val, string title, string desc)
        {
            controller = ctrl;
            role = r;
            paramVal = val;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 8.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == TargetMasterRole.SymbolTarget) controller.ShootSymbol(paramVal);
            else if (role == TargetMasterRole.MathTarget) controller.ShootMathTarget(paramVal);
            else controller.RotateMirror(paramVal);
        }
    }
}
