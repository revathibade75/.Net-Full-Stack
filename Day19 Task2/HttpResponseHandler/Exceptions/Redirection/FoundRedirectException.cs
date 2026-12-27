
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.Redirection
{
    public class FoundRedirectException : RedirectionException
    {
        public FoundRedirectException(string url, string redirectUrl)
            : base(302, "Found", url, redirectUrl,
                "The requested resource was found at a different location.")
        {
        }
    }
}
