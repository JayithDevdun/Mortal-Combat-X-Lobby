using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using ContractsLib;

namespace BusinessLib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Business Server starting...");

            ServiceHost host;
            NetTcpBinding tcp = new NetTcpBinding();
            host = new ServiceHost(typeof(BusinessServer));

            host.AddServiceEndpoint(typeof(BusinessServerInterface), tcp, "net.tcp://0.0.0.0:8200/BusinessService");

            host.Open();
            Console.WriteLine("Business Server Online");
            Console.ReadLine();
            host.Close();
        }
    }
}
