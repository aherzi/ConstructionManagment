using System;

namespace ConstructionApp.Shared
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public int SenderID { get; set; }
        public int RecipientID { get; set; }
        public string Message { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsRead { get; set; }
    }
}
