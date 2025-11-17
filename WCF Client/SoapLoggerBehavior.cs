
// This file contains the endpoint behavior to add the SOAP logger to the WCF client.

using System.ServiceModel.Channels; // For BindingParameterCollection
using System.ServiceModel.Description; // 
using System.ServiceModel.Dispatcher; // For IEndpointBehavior, EndpointDispatcher, ClientRuntime

namespace WcfClient
{
    // This class adds the SoapLogger message inspector to the WCF client endpoint.
    // It enables logging of SOAP requests and responses without modifying the service or client proxy logic.
    // In other words, SoapLogger is called automatically by WCF for each SOAP message sent or received by the client.
    public class SoapLoggerBehavior : IEndpointBehavior
    {
        // This method is called by WCF to allow adding custom binding parameters.
        public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters) { }

        // This method is called by WCF, letting you inject the inspector into the client runtime.  
        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            clientRuntime.MessageInspectors.Add(new SoapLogger());
        }

        // This method is called by WCF to allow modification of the endpoint dispatcher.
        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher) { }

        // This method is called by WCF to validate the endpoint.
        public void Validate(ServiceEndpoint endpoint) { }
    }
}