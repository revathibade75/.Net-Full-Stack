
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class ForbiddenException : ClientErrorException
    {
        public ForbiddenException(string url)
            : base(403, "Forbidden", url,
                "You do not have permission to access this resource.")
        {
        }
    }
}
