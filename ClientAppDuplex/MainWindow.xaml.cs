using System;
using System.Linq;
using System.ServiceModel;
using System.Windows;
using System.Collections.Generic;
using ContractsLib;
using DataLib;

namespace ClientAppDuplex
{
    public partial class MainWindow : Window
    {
        private LobbyServerDuplexInterface _client;
        private bool _handedOffClient = false;

        /*Constructor for initializing the MainWindow.
         It sets up the UI and establishes the client connection.*/
        public MainWindow()
        {
            try
            {
                InitializeComponent();
                SetupClient();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize MainWindow: {ex.Message}");
            }
        }

        /*Method to set up the duplex client connection with callback handler and binding configuration.*/
        private void SetupClient()
        {
            try
            {
                var callback = new CallbackHandler();

                var binding = new NetTcpBinding
                {
                    OpenTimeout = TimeSpan.FromSeconds(30),
                    CloseTimeout = TimeSpan.FromSeconds(30),
                    ReceiveTimeout = TimeSpan.FromMinutes(10),
                    SendTimeout = TimeSpan.FromSeconds(30),
                    MaxReceivedMessageSize = int.MaxValue,
                    MaxBufferSize = int.MaxValue,
                    MaxBufferPoolSize = long.MaxValue,
                    Security = new NetTcpSecurity { Mode = SecurityMode.None },
                    TransferMode = TransferMode.Buffered
                };
                binding.ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
                {
                    MaxStringContentLength = int.MaxValue,
                    MaxArrayLength = int.MaxValue,
                    MaxBytesPerRead = int.MaxValue,
                    MaxDepth = 64,
                    MaxNameTableCharCount = int.MaxValue
                };

                _client = new DuplexChannelFactory<LobbyServerDuplexInterface>(
                    callback,
                    binding,
                    new EndpointAddress("net.tcp://localhost:8100/LobbyServiceDuplex")
                ).CreateChannel();

                ((ICommunicationObject)_client).Open();

                CallbackHandler.SharedClient = _client;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to set up client: {ex.Message}");
            }
        }

        /*Event handler for login button click to authenticate user and open LobbyWindow.*/
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text?.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            try
            {
                if (_client != null && _client.Login(username))
                {
                    CallbackHandler.CurrentUser = username;

                    _handedOffClient = true;
                    var lobbyWindow = new LobbyWindow(username, _client);
                    lobbyWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username already exists. Please choose another.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login failed: {ex.Message}");
            }
        }

        /*Event handler for exit button click to shut down the application.*/
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to exit application: {ex.Message}");
            }
        }

        /*Override method to clean up client connection when the window is closed.*/
        protected override void OnClosed(EventArgs e)
        {
            if (!_handedOffClient && _client != null)
            {
                try
                {
                    ((ICommunicationObject)_client).Close();
                }
                catch
                {
                    ((ICommunicationObject)_client).Abort();
                }
            }
            base.OnClosed(e);
        }
    }

    [CallbackBehavior(ConcurrencyMode = ConcurrencyMode.Reentrant, UseSynchronizationContext = false)]
    public class CallbackHandler : ILobbyCallback
    {
        public static string CurrentUser { get; set; }
        public static LobbyServerDuplexInterface SharedClient { get; set; }

        public static event Action<
            List<Message>,
            List<Message>,
            List<SharedFile>,
            List<SharedFile>,
            List<Player>
        > OnRoomStatePushed;

        private static readonly Dictionary<string, string> _lastShownMsgIdByPeer =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /*Callback method to update room state and handle private message notifications.*/
        public void UpdateRoomState(
            List<Message> publicMessages,
            List<Message> privateMessages,
            List<SharedFile> publicFiles,
            List<SharedFile> privateFiles,
            List<Player> players)
        {
            Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
            {
                var roomWindow = Application.Current.Windows.OfType<RoomWindow>().FirstOrDefault();
                roomWindow?.UpdateDisplay(publicMessages, privateMessages, publicFiles, privateFiles, players);

                OnRoomStatePushed?.Invoke(publicMessages, privateMessages, publicFiles, privateFiles, players);

                if (!string.IsNullOrWhiteSpace(CurrentUser) && privateMessages != null && privateMessages.Count > 0)
                {
                    var incomingByPeer = privateMessages
                        .Where(m => m?.Recipient?.Name == CurrentUser)
                        .GroupBy(m => m.Sender.Name);

                    foreach (var g in incomingByPeer)
                    {
                        var latest = g.OrderBy(m => m.SentAtUtc).LastOrDefault();
                        if (latest == null) continue;

                        var peer = latest.Sender.Name;
                        if (_lastShownMsgIdByPeer.TryGetValue(peer, out var lastId) && lastId == latest.Id)
                            continue;

                        _lastShownMsgIdByPeer[peer] = latest.Id;
                        FocusOrOpenPrivateChat(peer);
                    }
                }
            }));
        }

        /*Helper method to focus existing or open new private chat window for a peer.*/
        private static void FocusOrOpenPrivateChat(string peer)
        {
            var existing = Application.Current.Windows
                .OfType<ClientAppDuplex.PrivateChatWindow>()
                .FirstOrDefault(w => string.Equals(w.Peer, peer, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                if (existing.WindowState == WindowState.Minimized)
                    existing.WindowState = WindowState.Normal;

                existing.Activate();
                existing.Focus();
            }
            else if (SharedClient != null && !string.IsNullOrEmpty(CurrentUser))
            {
                new ClientAppDuplex.PrivateChatWindow(CurrentUser, peer, SharedClient).Show();
            }
        }
    }
}