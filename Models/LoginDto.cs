using System.ComponentModel.DataAnnotations;

namespace MobileApi.Models
{
    public class LoginDto
    {
        [Required(ErrorMessage ="Username is Required")]
        public string username { get; set; }

        [Required(ErrorMessage ="Password Is Required")]
        [MinLength(3, ErrorMessage = "Password Can not be Less than 3 chars")]
        public string password { get; set; }

    }
}
