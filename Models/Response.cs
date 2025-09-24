using MobileApi.Entities;

namespace MobileApi.Models
{
    public class Response
    {

        public bool IsSuccessd { get; set; }


        public List<string> Errors { get; private set; }


        public Response()
        {
            IsSuccessd = false;
            Errors = new List<string>();

        }


        public void AddError(string error)
        {
            IsSuccessd = false;
            Errors.Add(error);
        }

    }


    public class LoginResponse : Response
    {
        public Person? Person { get; set; }

        public User? User { get; set; }
    }
}
