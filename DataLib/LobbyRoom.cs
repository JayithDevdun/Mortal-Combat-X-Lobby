using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace DataLib
{
    [DataContract]
    public class LobbyRoom
    {
        [DataMember]
        private String roomName;

        [DataMember]
        private List<Player> playerList;
        
        [DataMember]
        private List<Message> messageList;

        [DataMember]
        private List<SharedFile> sharedFileList;

        public LobbyRoom(String name) 
        {
            roomName = name;
            playerList = new List<Player>();
            messageList = new List<Message>();
            sharedFileList = new List<SharedFile>();
        }

        public string RoomName
        {
            get {  return roomName; } 
        }

        public List<Player> Players 
        {
            get { return playerList; }
        }

        public List<Message> Messages
        {
            get { return messageList; }
        }

        public List<SharedFile > SharedFiles
        { 
            get { return sharedFileList; } 
        }
    }
}
