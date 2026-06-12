# Mortal Combat X Lobby

##  Overview
This repository contains a *WPF-based lobby application* built in *Visual Studio 2022*.  
It simulates a game lobby system for Mortal Combat X with chat, file sharing, and room management features.  

The solution demonstrates two communication models implemented via WCF:
- *ClientAppDuplex* → Real-time updates using duplex callbacks.  
- *ClientAppPolling* → Periodic updates using polling with DispatcherTimer.  

Supporting libraries ensure modularity and maintainability:
- *BusinessLib* → Business logic and server rules.  
- *ContractsLib* → Shared service contracts/interfaces.  
- *DataLib* → Shared data models with serialization.  
- *ServerLib* → WCF server host implementation.  

UI is designed with *styled XAML, animations, and effects* to provide a futuristic, game-like feel.

---

##  Prerequisites
- *Visual Studio 2022* (Community, Professional, or Enterprise).  
- *.NET Framework 4.8* (or later) or *.NET 6/7* (with WPF support, depending on project target).  
- *Windows OS* (recommended for WPF).  
- *Git* (optional, for version control).  

---

##  Project Structure


Solution 'Mortal Combat X Lobby'
├── BusinessLib
│   ├── BusinessServer.cs
│   └── Program.cs
│
├── ClientAppDuplex
│   ├── MainWindow\.xaml / .cs
│   ├── LobbyWindow\.xaml / .cs
│   ├── RoomWindow\.xaml / .cs
│   └── PrivateChatWindow\.xaml / .cs
│
├── ClientAppPolling
│   ├── MainWindow\.xaml / .cs
│   ├── LobbyWindow\.xaml / .cs
│   ├── RoomWindow\.xaml / .cs
│   └── PrivateChatWindow\.xaml / .cs
│
├── ContractsLib
│   ├── BusinessServerInterface.cs
│   ├── LobbyServerDuplexInterface.cs
│   └── LobbyServerInterface.cs
│
├── DataLib
│   ├── LobbyRoom.cs
│   ├── Player.cs
│   ├── Message.cs
│   ├── SharedFile.cs
│   └── Lists (LobbyList, PlayerList)
│
└── ServerLib
├── LobbyServer.cs
└── Program.cs

`

---

##  Setup Instructions
1. *Clone or Open the Project*  
   ```bash
   git clone <repository-url>


Or open Mortal Combat X Lobby.sln in Visual Studio 2022.

2. *Restore Dependencies*

  * Right-click the solution in *Solution Explorer* → *Restore Packages*.

3. *Configure Backend (if needed)*

  * Update service endpoints in App.config or code-behind (e.g., LobbyWindow.xaml.cs).

4. *Build the Solution*

  * Menu → *Build > Build Solution* or press Ctrl+Shift+B.

5. *Run the Application*

  * Right-click ClientAppDuplex or ClientAppPolling → *Set as Startup Project*.
  * Run with F5 (debug) or Ctrl+F5 (without debugging).

---

##  Usage

### Login

* Application starts with MainWindow.xaml (Login).
* On success → navigates to LobbyWindow.

### Lobby Interface

* *Title Bar* → Shows (Duplex) Lobby Portal or (Polling) Lobby Portal.
* *Search Bar* → Filter rooms quickly.
* *Room List* → Shows all available rooms with hover effects.
* *Buttons*:

  * Create Room → Create a new lobby room.
  * Join Room → Enter selected room.
  * Logout → Exit to login screen.

### Features

* *UI/UX*

  * Neon-styled buttons with hover/press animations.
  * Shadow effects for depth.
  * Background image with semi-transparent overlays.
* *Chat*

  * Public and private messaging.
  * File sharing (with size validation).
* *Navigation*

  * Smooth flow between Login → Lobby → Room → Private Chat.

---

## License

This project was developed for *academic purposes* (Curtin University coursework).
Not intended for production use.

---

## Acknowledgements

* [Microsoft Docs – WCF & WPF](https://docs.microsoft.com/)
* Community resources (Stack Overflow, CodeProject, GitHub Samples).