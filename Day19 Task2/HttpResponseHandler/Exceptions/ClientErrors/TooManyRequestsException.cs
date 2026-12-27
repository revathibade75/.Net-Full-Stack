
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class TooManyRequestsException : ClientErrorException
    {
        public TooManyRequestsException(string url)
            : base(429, "Too Many Requests", url,
                "The maximum request limit has been exceeded.")
        {
        }
    }
}
