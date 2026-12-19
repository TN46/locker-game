using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage45MailNode : InteractiveObject
    {
        [SerializeField] private Stage45PostmanController controller;
        [SerializeField] private int mailboxIndex; // 0, 1, 2
        [SerializeField] private string recipientName = "Clara (Dock 7)";

        public int MailboxIndex => mailboxIndex;
        public override string ActionLabel => $"Deliver Letter to {recipientName}";

        public void ConfigureMailbox(Stage45PostmanController ctrl, int idx, string recipient)
        {
            controller = ctrl;
            mailboxIndex = idx;
            recipientName = recipient;
            objectName = $"Mailbox #{idx + 1} ({recipient})";
            canInspect = false;
            maxInteractDistance = 3.8f;
        }

        public override void Interact(InteractionManager manager)
        {
            controller?.TryDeliverSelectedToMailbox(mailboxIndex);
        }
    }
}
