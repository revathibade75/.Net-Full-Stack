
using HttpResponseHandler.Exceptions.Base;

namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class UnprocessableContentException : ClientErrorException
    {
        public UnprocessableContentException(string url)
            : base(422, "Unprocessable Content", url,
                "The request format is valid, but the field values are invalid.")
        {
        }
    }
}
