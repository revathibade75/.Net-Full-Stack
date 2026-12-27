
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class InternalServerErrorException : ServerErrorException
    {
        public InternalServerErrorException(string url)
            : base(500, "Internal Server Error", url,
                "An unexpected server error occurred.")
        {
        }
    }
}
