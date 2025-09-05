using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class LobbyList
    {
        [DataMember]
        private List<LobbyRoom> rooms;

        public LobbyList()
        {
            rooms = new List<LobbyRoom>();
        }

        public List<LobbyRoom> Rooms
        {
            get { return rooms; }
        }
    }
}
