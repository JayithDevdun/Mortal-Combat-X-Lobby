using System;
using System.Windows;
using ContractsLib;
using System.ServiceModel;

namespace ClientAppPolling
{
    public partial class MainWindow : Window
    {
        private LobbyServerInterface _client;

        public MainWindow()
        {
            InitializeComponent();

            /*Create and configure a custom NetTcpBinding for communication with the server
             Create a channel to connect to the LobbyServerInterface service at the specified endpoint*/

            var binding = new NetTcpBinding
            {
                Security = new NetTcpSecurity { Mode = SecurityMode.None },
                OpenTimeout = TimeSpan.FromSeconds(30),
                CloseTimeout = TimeSpan.FromSeconds(30),
                ReceiveTimeout = TimeSpan.FromMinutes(10),
                SendTimeout = TimeSpan.FromSeconds(30),
                MaxReceivedMessageSize = int.MaxValue,
                MaxBufferSize = int.MaxValue,
                MaxBufferPoolSize = long.MaxValue,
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

            _client = new ChannelFactory<LobbyServerInterface>(
                binding,
                new EndpointAddress("net.tcp://localhost:8100/LobbyService")
            ).CreateChannel();

            ((ICommunicationObject)_client).Open();
        }


        /*Event handler for the Login button click event
         Attempt to log in by calling the Login method on the server
        If login is successful, create and show the LobbyWindow
        Show error message if the username already exists*/
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text?.Trim();
            if (string.IsNullOrWhiteSpace(username) || username.Length > 20)
            {
                MessageBox.Show("Username must be 1-20 characters.");
                return;
            }

            try
            {
                if (_client.Login(username))
                {
                    LobbyWindow lobbyWindow = new LobbyWindow(username, _client);
                    lobbyWindow.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Username 'already exist use another'.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login failed: {ex.Message}");
            }
        }

        /*Event handler for the Exit button click event
         Shut down the entire application*/
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}