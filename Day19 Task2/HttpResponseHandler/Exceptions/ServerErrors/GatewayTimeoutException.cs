
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class GatewayTimeoutException : ServerErrorException
    {
        public GatewayTimeoutException(string url)
            : base(504, "Gateway Timeout", url,
                "The upstream server failed to respond within the time limit.")
        {
        }
    }
}
