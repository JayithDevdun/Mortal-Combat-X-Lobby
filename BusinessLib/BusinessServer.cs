using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractsLib;
using System.ServiceModel;
using DataLib;

namespace BusinessLib
{
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, UseSynchronizationContext = false)]
    internal class BusinessServer : BusinessServerInterface
    {
        private string dataURL = "net.tcp://localhost:8100/LobbyService";

        private LobbyServerInterface GetDataChannel()
        {
            NetTcpBinding tcp = new NetTcpBinding();
            ChannelFactory<LobbyServerInterface> factory = new ChannelFactory<LobbyServerInterface>(tcp, dataURL);
            return factory.CreateChannel();
        }

        public void Login(string username)
        {
            var data = GetDataChannel();
            data.Login(username);
        }

        public void Logout(string username)
        {
            var data = GetDataChannel();
            data.Logout(username);
        }

        public void CreateLobbyRoom(string roomName)
        {
            var data = GetDataChannel();
            data.CreateLobbyRoom(roomName);
        }

        public void JoinRoom(string username, string roomName)
        {
            var data = GetDataChannel();
            data.JoinRoom(username, roomName);
        }

        public void LeaveRoom(string username)
        {
            var data =GetDataChannel();
            data.LeaveRoom(username);
        }

        public void SendPublicMessage(string senderName, string messageContent)
        {
            var data = GetDataChannel();
            data.SendPublicMessage(senderName, messageContent);
        }

        public void SendPrivateMessage(string senderName, string recipientName, string messageContent)
        {
            var data = GetDataChannel();
            data.SendPrivateMessage(senderName, recipientName, messageContent);
        }

        public void SendPublicFile(String senderName, String fileName, byte[] file)
        {
            var data = GetDataChannel();
            data.SendPublicFile(senderName, fileName, file);
        }


        public void SendPrivateFile(string senderName, string recipientName, string fileName, byte[] file)
        {
            var data = GetDataChannel();
            data.SendPrivateFile(senderName ,recipientName, fileName, file);
        }

        public List<Message> GetRoomMessages(string username)
        {
            var data = GetDataChannel();
            List<Message> list = new List<Message>();
            list = data.GetRoomMessages(username);

            return list;
        }

        public List<Player> GetPlayersInRoom(string username)
        {
            var data = GetDataChannel();
            List<Player> list = new List<Player>();
            list = data.GetPlayersInRoom(username);

            return list;
        }

        public List<LobbyRoom> GetLobbyRooms()
        {
            var data = GetDataChannel();
            List<LobbyRoom> list = new List<LobbyRoom>();
            list = data.GetLobbyRooms();
            return list;
        }
    }
}
