using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using ContractsLib;

namespace ServerLib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lobby Server Running...");

            ServiceHost host;
            NetTcpBinding tcp = new NetTcpBinding();
            host = new ServiceHost(typeof(LobbyServer));

            host.AddServiceEndpoint(typeof(LobbyServerInterface), tcp, "net.tcp://0.0.0.0:8100/LobbyService");

            host.Open();
            Console.WriteLine("System Online");
            Console.ReadLine();

            host.Close();
        }
    }
}
