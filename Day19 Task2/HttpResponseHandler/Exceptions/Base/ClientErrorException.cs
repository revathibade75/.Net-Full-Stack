
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.Base
{
    public class ClientErrorException : HttpResponseException
    {
        public ClientErrorException(
            int statusCode,
            string statusName,
            string requestUrl,
            string message)
            : base(statusCode, statusName, requestUrl, message)
        {
        }
    }
}
