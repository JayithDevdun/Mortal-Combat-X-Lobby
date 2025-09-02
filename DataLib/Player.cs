using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib
{
    public class Player
    {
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
    }
}
