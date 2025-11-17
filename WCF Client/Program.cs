
// Amir Moeini Rad
// November 16, 2025

// This application as a WCF client.
// This app should be used along with the WCF server application.
// A client calls the service through a generated proxy (the HelloServiceClient in this example).
// To generate the proxy, a Connected Service is added to the project,
// The proxy class is generated from the service's metadata (WSDL).

using System;
using System.Net;


// This namespace is created automatically when adding a Connected Service.
// 'WCF_Client' is extracted from the name of the folder in which the service resides.
using WCF_Client.HelloService;

namespace WcfClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine("Windows Communication Foundation (WCF) Client in .NET Framework");
            Console.WriteLine("---------------------------------------------------------------\n");


            // The 'HelloServiceClient' class is generated automatically by adding a Connected Service.
            // In other words, this class is automatically generated from the service's metadata with this name: Service Name + Client.
            // WSDL (Web Services Description Language) is used to describe the service's metadata.
            // HelloServiceClient is the proxy class that lets the client call the service as if it were a local objec,
            // hiding all SOAP/HTTP communication details.
            // The proxy converts the call into a SOAP XML message, sends it over HTTP to the WCF service.
            // The service processes the request, returns a SOAP XML response, which the proxy converts back into a C# string.
            // If the WCF server/service is not running, the following line will throw an exception.            
            var client = new HelloServiceClient();
            
            Console.WriteLine("WCF Client was created.");
            Console.WriteLine("\n-----------------------");

            client.Endpoint.EndpointBehaviors.Add(new SoapLoggerBehavior());

            string result = client.SayHello("Amir");
            Console.WriteLine("\nResponse from WCF Service: " + result);
            Console.WriteLine("\n-----------------------");

            client.Close();
            Console.WriteLine("\nWCF Client was closed.");


            Console.WriteLine("\nDone.");
        }
    }
}
