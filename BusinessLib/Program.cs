using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using ContractsLib;

namespace BusinessLib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*This is the entry point of the Business Server application.
             It is responsible for initializing and hosting the BusinessServer service,
            which will listen for client requests over a TCP connection.
            It creates a ServiceHost, configures the NetTcpBinding, and opens the service*/
            Console.WriteLine("Business Server starting...");

            ServiceHost host;
            NetTcpBinding tcp = new NetTcpBinding();

            tcp.OpenTimeout = TimeSpan.FromMinutes(5);
            tcp.CloseTimeout = TimeSpan.FromMinutes(5);
            tcp.ReceiveTimeout = TimeSpan.FromMinutes(10);
            tcp.SendTimeout = TimeSpan.FromMinutes(10);

            tcp.MaxReceivedMessageSize = int.MaxValue;
            tcp.MaxBufferSize = int.MaxValue;
            tcp.MaxBufferPoolSize = long.MaxValue;

            tcp.ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
            {
                MaxStringContentLength = int.MaxValue,
                MaxArrayLength = int.MaxValue,
                MaxBytesPerRead = int.MaxValue,
                MaxDepth = 64,
                MaxNameTableCharCount = int.MaxValue
            };

            host = new ServiceHost(typeof(BusinessServer));

            host.AddServiceEndpoint(typeof(BusinessServerInterface), tcp, "net.tcp://0.0.0.0:8200/BusinessService"); // Changed to 8200

            try
            {
                host.Open();
                Console.WriteLine("Business Server Online on port 8200");
                Console.ReadLine();
            }
            catch (AddressAlreadyInUseException ex)
            {
                Console.WriteLine($"Error: {ex.Message}. Ensure port 8200 is free.");
            }
            finally
            {
                host.Close();
            }
        }
    }
}