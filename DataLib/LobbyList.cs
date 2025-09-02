using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib
{
    public class LobbyList
    {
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
