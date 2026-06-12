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
        private List<SharedFile> publicFiles;

        [DataMember]
        private List<SharedFile> privateFiles;

        [DataMember]
        private List<Message> publicMessages;

        [DataMember]
        private List<Message> privateMessages;

        public LobbyRoom(String name) 
        {
            roomName = name;
            playerList = new List<Player>();
            messageList = new List<Message>();
            publicMessages = new List<Message>();
            privateMessages = new List<Message>();
            publicFiles = new List<SharedFile>();
            privateFiles = new List<SharedFile>();
        }

        public List<Message> PublicMessages => publicMessages;
        public List<Message> PrivateMessages => privateMessages;

        public List<SharedFile> PublicFiles => publicFiles;
        public List<SharedFile> PrivateFiles => privateFiles;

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
    }
}
