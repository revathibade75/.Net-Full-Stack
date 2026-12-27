
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class BadRequestException : ClientErrorException
    {
        public BadRequestException(string url)
            : base(400, "Bad Request", url,
                "The request contains invalid data.")
        {
        }
    }
}
