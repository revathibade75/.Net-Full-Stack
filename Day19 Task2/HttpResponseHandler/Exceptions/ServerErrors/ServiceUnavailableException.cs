
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class ServiceUnavailableException : ServerErrorException
    {
        public ServiceUnavailableException(string url)
            : base(503, "Service Unavailable", url,
                "Server is temporarily unavailable.")
        {
        }
    }
}
