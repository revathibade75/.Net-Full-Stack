
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class NotImplementedException : ServerErrorException
    {
        public NotImplementedException(string url)
            : base(501, "Not Implemented", url,
                "The requested functionality is not supported by the server.")
        {
        }
    }
}
