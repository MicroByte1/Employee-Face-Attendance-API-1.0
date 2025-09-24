using MobileApi.Models;

namespace MobileApi
{
    public class BasicResponse
    {

        public bool isSuccess { get; set; } = false;

        public string? message { get; set; }

        public object? data { get; set; } = null;

        public List<string> errors { get; set; }



        public void SetResponse(Response response, string? message = null, object? data = null)
        {
            isSuccess = response.IsSuccessd;
            errors = response.Errors;
            this.message = message;
            this.data = data;
        }

    }
}
