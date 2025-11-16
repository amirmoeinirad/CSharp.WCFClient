
// This file contains a SOAP message logger for WCF client.

using System;
using System.ServiceModel; // For IClientChannel
using System.ServiceModel.Channels; // For Message
using System.ServiceModel.Dispatcher; // For IClientMessageInspector

namespace WcfClient
{
    // The 'IClientMessageInspector' interface allows inspection or modification of messages.
    public class SoapLogger : IClientMessageInspector
    {
        // The 'Message' class represents a SOAP message.
        // The 'IClientChannel' class represents the client channel used to send messages.
        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            Console.WriteLine("\nSOAP XML Request:\n" + request);
            return null;
        }


        // 'correlationState' is the object returned from 'BeforeSendRequest' method.
        public void AfterReceiveReply(ref Message reply, object correlationState)
        {
            Console.WriteLine("\nSOAP XML Reply:\n" + reply);
        }
    }
}