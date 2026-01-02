using System.Net.Http;

namespace BaxMIS.Mobile.Interface
{
    public interface IHTTPClientHandlerCreationService
    {
        HttpClientHandler GetInsecureHandler();
    }
}