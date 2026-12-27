
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.Redirection
{
    public class SeeOtherException : RedirectionException
    {
        public SeeOtherException(string url, string redirectUrl)
            : base(303, "See Other", url, redirectUrl,
                "Retrieve the requested resource from the new location.")
        {
        }
    }
}
