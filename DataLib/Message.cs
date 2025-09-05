using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        private String messageContent;

        public Message(Player sender, Player recepient = null, String messageContent = null) 
        {
            this.sender = sender;
            this.recipient = recepient;
            this.messageContent = messageContent;
        }
    }
}
