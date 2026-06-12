using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Runtime.Serialization;
using System.Collections.Concurrent;
using DataLib;
using ContractsLib;

namespace ServerLib
{
    [ServiceBehavior(
        ConcurrencyMode = ConcurrencyMode.Multiple,
        InstanceContextMode = InstanceContextMode.Single,
        UseSynchronizationContext = false)]
    internal class LobbyServer : LobbyServerInterface, LobbyServerDuplexInterface
    {
        private readonly object _lock = new object();
        private readonly ConcurrentDictionary<string, ILobbyCallback> _callbacks =
            new ConcurrentDictionary<string, ILobbyCallback>();

        private LobbyList lobbyList;
        private PlayerList playerList;

        /* Initializes the LobbyServer with a default room and empty player list.*/
        public LobbyServer()
        {
            lock (_lock)
            {
                lobbyList = new LobbyList();
                playerList = new PlayerList();
                lobbyList.Rooms.Add(new LobbyRoom("DefaultRoom"));
                Console.WriteLine("LobbyServer initialized successfully.");
            }
        }

        /* Attempts to retrieve the callback channel for the current WCF context.
         The callback channel or null if it cannot be retrieved.*/
        private ILobbyCallback TryGetCallback()
        {
            try { return OperationContext.Current?.GetCallbackChannel<ILobbyCallback>(); }
            catch { return null; }
        }

        /* Broadcasts the current state of a room (messages, files, players) to all connected clients in that room.
         The room which needs it's state to be broadcasted*/
        private void BroadcastRoomState(LobbyRoom room)
        {
            if (room == null) return;

            List<Player> playersSnapshot;
            List<Message> publicMsgsSnapshot;
            List<Message> privateMsgsSnapshot;
            List<SharedFile> publicFilesSnapshot;
            List<SharedFile> privateFilesSnapshot;

            lock (_lock)
            {
                playersSnapshot = room.Players.ToList();
                publicMsgsSnapshot = room.PublicMessages.ToList();
                privateMsgsSnapshot = room.PrivateMessages.ToList();
                publicFilesSnapshot = room.PublicFiles.ToList();
                privateFilesSnapshot = room.PrivateFiles.ToList();
            }

            foreach (var p in playersSnapshot)
            {
                if (_callbacks.TryGetValue(p.Name, out var cb) && cb != null)
                {
                    var myPrivMsgs = privateMsgsSnapshot
                        .Where(m => (m.Recipient?.Name == p.Name) || (m.Sender.Name == p.Name))
                        .ToList();

                    var myPrivFiles = privateFilesSnapshot
                        .Where(f => (f.Recipient?.Name == p.Name) || (f.Sender.Name == p.Name))
                        .ToList();

                    try
                    {
                        cb.UpdateRoomState(publicMsgsSnapshot, myPrivMsgs, publicFilesSnapshot, myPrivFiles, playersSnapshot);
                    }
                    catch
                    {
                        _callbacks.TryRemove(p.Name, out _);
                    }
                }
            }
        }

        /* Logs a user into the lobby system and registers their callback for duplex communication.
           True if login is successful; false if the username already exists.*/
        public bool Login(string username)
        {
            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username))
                        throw new ArgumentException("Username cannot be empty.");

                    if (playerList.players.Any(p => p.Name == username))
                    {
                        Console.WriteLine($"Login attempt failed: Username '{username}' already exists.");
                        return false;
                    }

                    playerList.players.Add(new Player(username));
                    Console.WriteLine($"User '{username}' logged in successfully.");

                    var cb = TryGetCallback();
                    if (cb != null) _callbacks[username] = cb;

                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Login error for '{username}': {ex.Message}");
                    throw;
                }
            }
        }

        /*Logs a user out of the system, removes them from their room if present, and unregisters their callback.
         removes the player from the player list*/
        public void Logout(string username)
        {
            LobbyRoom oldRoom = null;

            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username))
                        throw new ArgumentException("Username cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);
                    if (player != null)
                    {
                        if (player.Room != null)
                        {
                            oldRoom = player.Room;
                            player.Room.Players.Remove(player);
                            player.Room = null;
                        }

                        playerList.players.Remove(player);
                        Console.WriteLine($"User '{username}' logged out successfully.");
                    }
                    else
                    {
                        Console.WriteLine($"Logout attempt failed: User '{username}' not found.");
                    }

                    _callbacks.TryRemove(username, out _);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Logout error for '{username}': {ex.Message}");
                    throw;
                }
            }

            if (oldRoom != null) BroadcastRoomState(oldRoom);
        }

        /*Creates a new lobby room with the specified name.
         throws an error if a room with given name already exists*/
        public void CreateLobbyRoom(string roomName)
        {
            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(roomName))
                        throw new ArgumentException("Room name cannot be empty.");

                    if (lobbyList.Rooms.Any(r => r.RoomName == roomName))
                        throw new InvalidOperationException($"Lobby '{roomName}' already exists.");

                    lobbyList.Rooms.Add(new LobbyRoom(roomName));
                    Console.WriteLine($"Room '{roomName}' created successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"CreateLobbyRoom error for '{roomName}': {ex.Message}");
                    throw;
                }
            }
        }

        /*Allows a user to join an existing room.
         Removes them from their current room if he is in any*/
        public void JoinRoom(string username, string roomName)
        {
            LobbyRoom room;

            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(roomName))
                        throw new ArgumentException("Username and room name cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);
                    room = lobbyList.Rooms.FirstOrDefault(r => r.RoomName == roomName);

                    if (player == null) throw new InvalidOperationException($"Player '{username}' does not exist.");
                    if (room == null) throw new InvalidOperationException($"Room '{roomName}' does not exist.");

                    if (player.Room != null)
                    {
                        player.Room.Players.Remove(player);
                    }

                    room.Players.Add(player);
                    player.Room = room;

                    Console.WriteLine($"User '{username}' joined room '{roomName}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"JoinRoom error for '{username}' in '{roomName}': {ex.Message}");
                    throw;
                }
            }

            BroadcastRoomState(room);
        }

        /*Removes a user from their current room.*/
        public void LeaveRoom(string username)
        {
            LobbyRoom room = null;

            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username))
                        throw new ArgumentException("Username cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);

                    if (player?.Room != null)
                    {
                        room = player.Room;
                        player.Room.Players.Remove(player);
                        player.Room = null;
                        Console.WriteLine($"User '{username}' left room.");
                    }
                    else
                    {
                        throw new InvalidOperationException($"Player '{username}' is not currently in a room.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"LeaveRoom error for '{username}': {ex.Message}");
                    throw;
                }
            }

            if (room != null) BroadcastRoomState(room);
        }

        /*Sends a public message from a user to everyone in the same room.*/
        public void SendPublicMessage(string senderName, string messageContent)
        {
            LobbyRoom room;

            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(senderName) || string.IsNullOrWhiteSpace(messageContent))
                        throw new ArgumentException("Sender name and message content cannot be empty.");

                    var sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
                    if (sender?.Room == null)
                        throw new InvalidOperationException($"Player '{senderName}' is not in a room.");

                    room = sender.Room;
                    room.PublicMessages.Add(new Message(sender, null, messageContent));
                    Console.WriteLine($"Public message sent by '{senderName}': {messageContent}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SendPublicMessage error for '{senderName}': {ex.Message}");
                    throw;
                }
            }

            BroadcastRoomState(room);
        }

        /*Sends a private message from one user to another within the same room.*/
        public void SendPrivateMessage(string senderName, string recipientName, string messageContent)
        {
            LobbyRoom room;

            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(senderName) ||
                        string.IsNullOrWhiteSpace(recipientName) ||
                        string.IsNullOrWhiteSpace(messageContent))
                        throw new ArgumentException("Sender, recipient, and message content cannot be empty.");

                    var sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
                    var recipient = playerList.players.FirstOrDefault(p => p.Name == recipientName);

                    if (sender == null || recipient == null || sender.Room != recipient.Room)
                        throw new InvalidOperationException($"Sender '{senderName}' or recipient '{recipientName}' does not exist or are not in the same room.");

                    room = sender.Room;
                    room.PrivateMessages.Add(new Message(sender, recipient, messageContent));
                    Console.WriteLine($"Private message from '{senderName}' to '{recipientName}': {messageContent}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SendPrivateMessage error for '{senderName}' to '{recipientName}': {ex.Message}");
                    throw;
                }
            }

            BroadcastRoomState(room);
        }

        /*Sends a public file (shared with all players in the room)
         File is written to a byte array*/
        public void SendPublicFile(string senderName, string fileName, byte[] file)
        {
            LobbyRoom room;

            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(senderName) || string.IsNullOrWhiteSpace(fileName) || file == null)
                        throw new ArgumentException("Sender name, file name, and file content cannot be empty.");

                    var sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
                    if (sender?.Room == null)
                        throw new InvalidOperationException($"Player '{senderName}' is not in a room.");
                    if (file.Length > 10 * 1024 * 1024)
                        throw new InvalidOperationException("File size exceeds 10MB limit.");

                    room = sender.Room;
                    room.PublicFiles.Add(new SharedFile(fileName, file, sender, null));
                    Console.WriteLine($"Public file '{fileName}' sent by '{senderName}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SendPublicFile error for '{senderName}': {ex.Message}");
                    throw;
                }
            }

            BroadcastRoomState(room);
        }

        /*Sends a private file from one user to another within the same room.*/
        public void SendPrivateFile(string senderName, string recipientName, string fileName, byte[] file)
        {
            LobbyRoom room;

            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(senderName) ||
                        string.IsNullOrWhiteSpace(recipientName) ||
                        string.IsNullOrWhiteSpace(fileName) ||
                        file == null)
                        throw new ArgumentException("Sender, recipient, file name, and file content cannot be empty.");

                    var sender = playerList.players.FirstOrDefault(p => p.Name == senderName);
                    var recipient = playerList.players.FirstOrDefault(p => p.Name == recipientName);

                    if (sender == null || recipient == null || sender.Room != recipient.Room)
                        throw new InvalidOperationException($"Sender '{senderName}' or recipient '{recipientName}' does not exist or are not in the same room.");

                    if (file.Length > 10 * 1024 * 1024)
                        throw new InvalidOperationException("File size exceeds 10MB limit.");

                    room = sender.Room;
                    room.PrivateFiles.Add(new SharedFile(fileName, file, sender, recipient));
                    Console.WriteLine($"Private file '{fileName}' sent from '{senderName}' to '{recipientName}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SendPrivateFile error for '{senderName}' to '{recipientName}': {ex.Message}");
                    throw;
                }
            }

            BroadcastRoomState(room);
        }

        /*Retrieves all public messages from the room the user is currently in.*/
        public List<Message> GetPublicMessages(string username)
        {
            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username))
                        throw new ArgumentException("Username cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);
                    var messages = player?.Room?.PublicMessages.ToList() ?? new List<Message>();
                    Console.WriteLine($"Retrieved {messages.Count} public messages for '{username}'.");
                    return messages;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetPublicMessages error for '{username}': {ex.Message}");
                    throw;
                }
            }
        }

        /* Retrieves all private messages exchanged between the user and another specified user in the same room.*/
        public List<Message> GetPrivateMessages(string username, string otherUser)
        {
            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(otherUser))
                        throw new ArgumentException("Username and other user cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);
                    if (player?.Room == null) return new List<Message>();

                    var messages = player.Room.PrivateMessages
                        .Where(m => (m.Sender.Name == username && m.Recipient?.Name == otherUser) ||
                                    (m.Sender.Name == otherUser && m.Recipient?.Name == username))
                        .ToList();

                    Console.WriteLine($"Retrieved {messages.Count} private messages for '{username}' with '{otherUser}'.");
                    return messages;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetPrivateMessages error for '{username}' with '{otherUser}': {ex.Message}");
                    throw;
                }
            }
        }

        /*Retrieves all public files shared in the room the user is in.*/
        public List<SharedFile> GetPublicFiles(string username)
        {
            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username))
                        throw new ArgumentException("Username cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);
                    var files = player?.Room?.PublicFiles.ToList() ?? new List<SharedFile>();
                    Console.WriteLine($"Retrieved {files.Count} public files for '{username}'.");
                    return files;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetPublicFiles error for '{username}': {ex.Message}");
                    throw;
                }
            }
        }

        /*Retrieves all private files exchanged between the user and another user in the same room.*/
        public List<SharedFile> GetPrivateFiles(string username, string otherUser)
        {
            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(otherUser))
                        throw new ArgumentException("Username and other user cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);
                    if (player?.Room == null) return new List<SharedFile>();

                    var files = player.Room.PrivateFiles
                        .Where(f => (f.Sender.Name == username && f.Recipient?.Name == otherUser) ||
                                    (f.Sender.Name == otherUser && f.Recipient?.Name == username))
                        .ToList();

                    Console.WriteLine($"Retrieved {files.Count} private files for '{username}' with '{otherUser}'.");
                    return files;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetPrivateFiles error for '{username}' with '{otherUser}': {ex.Message}");
                    throw;
                }
            }
        }

        /*Gets a list of players currently in the same room as the specified user.*/
        public List<Player> GetPlayersInRoom(string username)
        {
            lock (_lock)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(username))
                        throw new ArgumentException("Username cannot be empty.");

                    var player = playerList.players.FirstOrDefault(p => p.Name == username);
                    var players = player?.Room?.Players ?? new List<Player>();
                    Console.WriteLine($"Retrieved {players.Count} players in room for '{username}'.");
                    return players;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetPlayersInRoom error for '{username}': {ex.Message}");
                    throw;
                }
            }
        }

        /*Retrieves a list of all available lobby rooms.*/
        public List<LobbyRoom> GetLobbyRooms()
        {
            lock (_lock)
            {
                try
                {
                    var rooms = lobbyList.Rooms.ToList();
                    Console.WriteLine($"Retrieved {rooms.Count} lobby rooms.");
                    return rooms;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetLobbyRooms error: {ex.Message}");
                    throw;
                }
            }
        }
    }
}
