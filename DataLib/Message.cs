using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib
{
    public class Message
    {
        private Player sender;
        private Player recipient;
        private String messageContent;

        public Message(Player sender, Player recepient = null, String messageContent = null) 
        {
            this.sender = sender;
            this.recipient = recepient;
            this.messageContent = messageContent;
        }
    }
}
