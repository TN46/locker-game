using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum ShootingRole { MovingTarget, SearchBox, ControlPanel }

    public class Stage72ShootingNode : InteractiveObject
    {
        [SerializeField] private Stage72ShootingController controller;
        [SerializeField] private ShootingRole role;
        [SerializeField] private int itemValue; // Target number (4, 7, 9) or Storage index (0..4)

        public override string ActionLabel => role switch
        {
            ShootingRole.MovingTarget => $"Shoot Target #{itemValue}",
            ShootingRole.SearchBox => $"Search {objectName}",
            _ => "Inspect Shooting Control Panel"
        };

        public void ConfigureNode(Stage72ShootingController ctrl, ShootingRole r, int val, string title, string desc)
        {
            controller = ctrl;
            role = r;
            itemValue = val;
            objectName = title;
            inspectDescription = desc;
            canInspect = true;
            maxInteractDistance = 8.5f;
        }

        public override void Interact(InteractionManager manager)
        {
            if (controller == null) return;
            if (role == ShootingRole.MovingTarget) controller.ShootTarget(itemValue);
            else if (role == ShootingRole.SearchBox) controller.SearchStorage(itemValue);
            else controller.InspectControlPanel();
        }
    }
}
