
// This file contains a SOAP message logger for WCF client.

using System;
using System.ServiceModel; // For IClientChannel
using System.ServiceModel.Channels; // For Message
using System.ServiceModel.Dispatcher; // For IClientMessageInspector

namespace WcfClient
{
    // The 'IClientMessageInspector' interface allows inspection or modification of SOAP XML messages.
    // The SOAP messages are sent or received over the network using the HTTP protocol.
    // The messages are put inside the HTTP body/payload.
    public class SoapLogger : IClientMessageInspector
    {
        // This method is called before a request message is sent to the service.
        // However, the method is called after the message is created but before it is sent over the network to the service.
        // The 'Message' class represents a SOAP message.
        // The 'IClientChannel' class represents the client channel used to send messages.
        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            Console.WriteLine("\nSOAP XML Request Message:\n" + request);
            return null;
        }


        // This method is called after a reply message is received from the service.
        // However, the method is called before the message is sent back to the client application.
        // 'correlationState' is the object returned from 'BeforeSendRequest' method.
        public void AfterReceiveReply(ref Message reply, object correlationState)
        {
            Console.WriteLine("\nSOAP XML Reply Message:\n" + reply);
        }
    }
}