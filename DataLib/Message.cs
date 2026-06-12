using System;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class Message
    {
        [DataMember]
        private Player sender;

        [DataMember]
        private Player recipient;

        [DataMember]
        private string messageContent;

        // NEW: uniquely identify and order messages
        [DataMember]
        private string id;

        [DataMember]
        private DateTime sentAtUtc;

        public Message(Player sender, Player recepient = null, string messageContent = null)
        {
            this.sender = sender;
            this.recipient = recepient;
            this.messageContent = messageContent;

            // assign unique id & timestamp for popup-detection and ordering
            id = Guid.NewGuid().ToString("N");
            sentAtUtc = DateTime.UtcNow;
        }

        public Player Sender => sender;
        public Player Recipient => recipient;
        public string Content => messageContent;

        // NEW: public accessors
        public string Id => id;
        public DateTime SentAtUtc => sentAtUtc;

        public override string ToString()
        {
            if (recipient == null)
                return $"{sender.Name}: {messageContent}";  // public message
            else
                return $" {sender.Name}: {messageContent}";
        }
    }
}
