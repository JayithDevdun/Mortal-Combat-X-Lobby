using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class Player
    {
        [DataMember]
        private String userName;

        private LobbyRoom room;

        public Player(String name)
        {
            userName = name;
        }

        public string Name
        {
            get { return userName; }
        }

        public LobbyRoom Room
        {
            get { return room; }
            set { room = value; }
        }

        public override string ToString()
        {
            return Name; // Display name instead of type
        }
    }
}