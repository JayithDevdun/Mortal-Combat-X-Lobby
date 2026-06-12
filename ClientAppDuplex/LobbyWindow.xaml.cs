using ContractsLib;
using Microsoft.VisualBasic;
using System;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Collections.Generic;
using DataLib;
using System.Timers;

namespace ClientAppDuplex
{
    [CallbackBehavior(ConcurrencyMode = ConcurrencyMode.Reentrant, UseSynchronizationContext = false)]
    public partial class LobbyWindow : Window, ILobbyCallback
    {
        private readonly string _username;
        private readonly LobbyServerDuplexInterface _client;
        private readonly InstanceContext _callbackInstance;
        private readonly System.Timers.Timer _roomSyncTimer;

        /*Constructor for initializing the LobbyWindow.
         It initializes required fields, sets up the callback instance, starts a room synchronization timer,
        and loads the list of rooms when the window is loaded.*/
        public LobbyWindow(string username, LobbyServerDuplexInterface client)
        {
            try
            {
                InitializeComponent();
                _username = username ?? throw new ArgumentNullException(nameof(username), "Username cannot be null.");
                _client = client ?? throw new ArgumentNullException(nameof(client), "Client interface cannot be null.");
                _callbackInstance = new InstanceContext(this);

                _roomSyncTimer = new System.Timers.Timer(5000) { AutoReset = true };
                _roomSyncTimer.Elapsed += (s, e) => Dispatcher.Invoke(() =>
                {
                    if (IsLoaded)
                        LoadRooms();
                });
                _roomSyncTimer.Start();

                Loaded += Window_Loaded;
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Initialization failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }

        /*Event handler for the window's Loaded event. 
         It animates the appearance of the room list and scales the room list UI.*/
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DoubleAnimation animation = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromSeconds(1),
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                };
                lstRooms.BeginAnimation(OpacityProperty, animation);

                DoubleAnimation scaleAnimation = new DoubleAnimation
                {
                    From = 0.9,
                    To = 1,
                    Duration = TimeSpan.FromSeconds(0.8),
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                };
                RoomListScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
                RoomListScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to apply animations: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /*Loads the available rooms from the server and updates the room list UI.
         It is called both initially and periodically (via the sync timer).*/
        private void LoadRooms()
        {
            try
            {
                var allRooms = _client.GetLobbyRooms().Select(r => r.RoomName).ToList();
                lstRooms.ItemsSource = allRooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load rooms: {ex.Message}\nPlease check server configuration and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /*Updates the room list UI with a new list of rooms. 
         This method is called from the server callback to refresh the room list.*/
        public void UpdateRoomList(List<LobbyRoom> rooms)
        {
            if (rooms != null)
            {
                Dispatcher.Invoke(() => lstRooms.ItemsSource = rooms.Select(r => r.RoomName).ToList());
            }
        }

        public void UpdateRoomState(List<Message> publicMessages, List<Message> privateMessages, List<SharedFile> publicFiles, List<SharedFile> privateFiles, List<Player> players)
        {

        }

        /*Event handler for the search text box. Filters the list of rooms based on user input.
         It updates the room list with only the rooms matching the search text.*/
        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text?.Trim().ToLower();
                var allRooms = _client.GetLobbyRooms().Select(r => r.RoomName).ToList();
                var filteredRooms = string.IsNullOrEmpty(searchText)
                    ? allRooms
                    : allRooms.Where(r => r.ToLower().Contains(searchText)).ToList();
                lstRooms.ItemsSource = filteredRooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to filter rooms: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /*Event handler for creating a new room. It prompts the user for a room name and validates the input.
         If valid, it calls the server to create the room and updates the room list.*/
        private void CreateRoom_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string roomName = Interaction.InputBox("Enter room name:", "Create Room");
                if (string.IsNullOrWhiteSpace(roomName) || roomName.Length > 20)
                {
                    MessageBox.Show("Room name must be 1-20 characters.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var existingRooms = _client.GetLobbyRooms().Select(r => r.RoomName).ToList();
                if (existingRooms.Contains(roomName, StringComparer.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Room '{roomName}' already exists. Please choose a different name.", "Duplicate Room", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _client.CreateLobbyRoom(roomName);
                LoadRooms();
                MessageBox.Show($"Room '{roomName}' created.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create room: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /*Event handler for joining a room. It checks if a room is selected, and if so, attempts to join it.
         If successful, it opens a new window for the room and hides the lobby window.*/
        private async void JoinRoom_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string roomName = lstRooms.SelectedItem as string;
                if (string.IsNullOrEmpty(roomName))
                {
                    MessageBox.Show("Please select a room.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                _roomSyncTimer?.Stop();
                await Task.Run(() => _client.JoinRoom(_username, roomName));
                var roomWindow = new RoomWindow(_username, roomName, _client);
                roomWindow.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to join room: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                _roomSyncTimer?.Start(); 
            }
        }

        /*Event handler for logging out. It prompts the user for confirmation and shuts down the application.
         */
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _roomSyncTimer?.Stop();
                    _roomSyncTimer?.Dispose();
                    _client.Logout(_username);
                    Application.Current.Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Logout failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /*Override the OnClosed method to ensure proper cleanup when the window is closed
         This ensures that the timer is stopped and disposed, and communication is closed.*/
        protected override void OnClosed(EventArgs e)
        {
            try
            {
                _roomSyncTimer?.Stop();
                _roomSyncTimer?.Dispose();
                if (_client is ICommunicationObject commObj)
                {
                    commObj.Abort();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to clean up channel: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            base.OnClosed(e);
        }

        /*Returns the user to the lobby view after they leave a room.
         It reloads the room list and brings the lobby window back into focus.*/
        public void ReturnToLobby()
        {
            try
            {
                _roomSyncTimer?.Start(); 
                LoadRooms(); 
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to return to lobby: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}