using Microsoft.IdentityModel.Tokens;
using MobileApi.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MobileApi.Models
{
    public class UserDto
    {

        // userdata
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(3, ErrorMessage = "Password Can not be Less than 3 chars")]
        public string Password { get; set; }


        public string? Email { get; set; }
        [JsonIgnore]
        public bool? IsActive { get; set; } // if null default = true
        [JsonIgnore]
        public DateTime? ExpirationDate { get; set; } //if null default = Datetime.Now.AddYears(1)

        [JsonIgnore]
        public string? Name { get; set; }
        [JsonIgnore]
        public int? EmployeeId { get; set; }




        public User GetUserEntity()
        {
            var user = new User()
            {
                UserName = Username,
                Email = Email.IsNullOrEmpty() ? string.Empty : Email,
                IsAvtive = IsActive.HasValue ? IsActive.Value : true,
                ExpirationDate = (ExpirationDate != null && ExpirationDate.HasValue) ? ExpirationDate.Value : DateTime.Now.AddYears(1),
            };
            return user;
        }

    }
}
