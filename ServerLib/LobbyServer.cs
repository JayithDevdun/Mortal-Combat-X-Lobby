using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLib;
using ContractsLib;
using System.ServiceModel;

namespace ServerLib
{
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, UseSynchronizationContext = false)]
    internal class LobbyServer : LobbyServerInterface
    {
        LobbyList lobbyList;
        PlayerList playerList;
        
        public LobbyServer()
        {
            lobbyList = new LobbyList();
            playerList = new PlayerList();
        }

        public void Login(string username)
        {
            if (playerList.players.Any(p => p.Name == username))
            {
                throw new InvalidOperationException($"User '{username}' already exists.");
            }
            else
            {
                playerList.players.Add(new Player(username));
            }
        }

        public void Logout(string username)
        {
            Player player = playerList.players.FirstOrDefault(p => p.Name == username);
            if (player != null)
            {
                LeaveRoom(username);
                playerList.players.Remove(player);
            }
        }

        public void CreateLobbyRoom(string roomName)
        {

            if (lobbyList.Rooms.Any(r => r.RoomName == roomName))
            {
                throw new InvalidOperationException($"lobby already exists.");
            }
            else
            {
                lobbyList.Rooms.Add(new LobbyRoom(roomName));
            }
        }

        public void JoinRoom(string username, string roomName)
        {
            Player player = playerList.players.FirstOrDefault(p => p.Name == username);
            LobbyRoom room = lobbyList.Rooms.FirstOrDefault(r => r.RoomName == roomName);


            if (player != null && room != null)
            {
                if (player.Room != null) 
                {
                    LeaveRoom(username);
                    room.Players.Add(player);
                    player.Room = room;
                }
            }
            else
            {
                throw new InvalidOperationException($"The player does not exist or false roomname");
            }
        }

        public void LeaveRoom(string username)
        {
            Player player = playerList.players.FirstOrDefault(p => p.Name == username);

            if (player?.Room != null)
            {
                player.Room.Players.Remove(player);
                player.Room = null;
            }
            else
            {
                throw new InvalidOperationException($"Player '{username}' is not currently in a room.");
            }
        }

        public void SendPublicMessage(string senderName, string messageContent)
        {
            Player sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
            if (sender?.Room == null)
            {
                throw new InvalidOperationException($"The player does not exist or false roomname");
            }

            Message message = new Message(sender, null, messageContent);
            sender.Room.Messages.Add(message);
        }

        public void SendPrivateMessage(string senderName, string recipientName, string messageContent)
        {
            Player sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
            Player recipient = playerList.players.FirstOrDefault(p => p.Name == recipientName);

            if (sender == null || recipient == null || sender.Room != recipient.Room)
            {
                throw new InvalidOperationException($"The sender/recipient does not exist or not in the same room");
            }

            Message message = new Message(sender, recipient, messageContent);
            sender.Room.Messages.Add(message); // Still stored in room's messages.
        }

        public void SendPublicFile(String senderName, String fileName, byte[] file)
        {
            Player sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
            if (sender?.Room == null)
            {
                throw new InvalidOperationException($"The player does not exist or false roomname");
            }

            SharedFile sharedFile = new SharedFile(fileName, file, sender, null);
            sender.Room.SharedFiles.Add(sharedFile);
        }

        public void SendPrivateFile(string senderName, string recipientName, string fileName, byte[] file)
        {
            Player sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
            Player recipient = playerList.players.FirstOrDefault(p => p.Name == recipientName);

            if (sender == null || recipient == null || sender.Room != recipient.Room)
            {
                throw new InvalidOperationException($"The sender/recipient does not exist or not in the same room");
            }

            SharedFile sharedFile = new SharedFile(fileName, file, sender, recipient);
            sender.Room.SharedFiles.Add(sharedFile); //still stored in rooms shared files
        }

        public List<Message> GetRoomMessages(string username)
        {
            Player player = playerList.players.FirstOrDefault(p => p.Name == username);
            return player?.Room?.Messages ?? new List<Message>();
        }

        public List<Player> GetPlayersInRoom(string username)
        {
            Player player = playerList.players.FirstOrDefault(p => p.Name == username);
            return player?.Room?.Players ?? new List<Player>();
        }

        public List<LobbyRoom> GetLobbyRooms()
        {
            return lobbyList.Rooms;
        }
    }
}
