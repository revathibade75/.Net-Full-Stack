
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.Redirection
{
    public class MovedPermanentlyException : RedirectionException
    {
        public MovedPermanentlyException(string url, string redirectUrl)
            : base(301, "Moved Permanently", url, redirectUrl,
                "The requested resource has moved permanently.")
        {
        }
    }
}
