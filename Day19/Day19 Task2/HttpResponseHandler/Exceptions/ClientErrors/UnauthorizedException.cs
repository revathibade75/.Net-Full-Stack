
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class UnauthorizedException : ClientErrorException
    {
        public UnauthorizedException(string url)
            : base(401, "Unauthorized", url,
                "Authentication token is missing or invalid.")
        {
        }
    }
}
