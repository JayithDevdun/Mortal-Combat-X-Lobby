using System;
using System.Linq;
using System.ServiceModel;
using System.Net.NetworkInformation;
using ContractsLib;

namespace ServerLib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lobby Server Running...");

            /*This is the entry point for the Lobby Server application. It configures and starts the
             WCF (Windows Communication Foundation) service that hosts the lobby server for client
            communication using the TCP protocol.*/

            ServiceHost host;
            var tcp = new NetTcpBinding
            {
                OpenTimeout = TimeSpan.FromMinutes(5),
                CloseTimeout = TimeSpan.FromMinutes(5),
                ReceiveTimeout = TimeSpan.FromMinutes(10),
                SendTimeout = TimeSpan.FromMinutes(10),
                MaxReceivedMessageSize = int.MaxValue,
                MaxBufferSize = int.MaxValue,
                MaxBufferPoolSize = long.MaxValue,
                Security = { Mode = SecurityMode.None } 
            };

            tcp.ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
            {
                MaxStringContentLength = int.MaxValue,
                MaxArrayLength = int.MaxValue,
                MaxBytesPerRead = int.MaxValue,
                MaxDepth = 64,
                MaxNameTableCharCount = int.MaxValue
            };

            host = new ServiceHost(typeof(LobbyServer));

            string pollingAddress = "net.tcp://0.0.0.0:8100/LobbyService";
            string duplexAddress = "net.tcp://0.0.0.0:8100/LobbyServiceDuplex";

            try
            {
                var ipGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
                var tcpConnections = ipGlobalProperties.GetActiveTcpConnections();
                if (tcpConnections.Any(c => c.LocalEndPoint.Port == 8100))
                {
                    Console.WriteLine("Error: Port 8100 is already in use. Please free the port and try again.");
                    return;
                }

                host.AddServiceEndpoint(typeof(LobbyServerInterface), tcp, pollingAddress);
                host.AddServiceEndpoint(typeof(LobbyServerDuplexInterface), tcp, duplexAddress);

                host.Open();
                Console.WriteLine("System Online:");
                Console.WriteLine($"  Polling endpoint : {pollingAddress}");
                Console.WriteLine($"  Duplex endpoint  : {duplexAddress}");
                Console.WriteLine("Press ENTER to stop.");
                Console.ReadLine();
            }
            catch (AddressAlreadyInUseException ex)
            {
                Console.WriteLine($"Error: {ex.Message}. Ensure port 8100 is free.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting server: {ex.Message}");
            }
            finally
            {
                try
                {
                    if (host.State == CommunicationState.Faulted) host.Abort();
                    else host.Close();
                }
                catch
                {
                    host.Abort();
                }
            }
        }
    }
}
