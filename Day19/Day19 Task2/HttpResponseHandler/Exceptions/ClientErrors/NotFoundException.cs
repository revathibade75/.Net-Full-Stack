
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class NotFoundException : ClientErrorException
    {
        public NotFoundException(string url)
            : base(404, "Not Found", url,
                "The requested resource does not exist.")
        {
        }
    }
}
