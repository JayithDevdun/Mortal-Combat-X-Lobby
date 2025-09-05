using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class PlayerList
    {
        [DataMember]
        private List<Player> playerList;

        public PlayerList() 
        {
            playerList = new List<Player>();
        }

        public List<Player> players 
        {
            get { return playerList; }
        }
    }
}
