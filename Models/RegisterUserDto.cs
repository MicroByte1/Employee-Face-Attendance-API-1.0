using MobileApi.Entities;
using System.ComponentModel.DataAnnotations;
namespace MobileApi.Models
{
    public class RegisterEmployeeDto : UserDto
    {

        // personal data
        [Required(ErrorMessage = "First name Must be required")]
        public string Firstname { get; set; }
        [Required(ErrorMessage = "Last name Must be required")]
        public string Lastname { get; set; }
        [Required(ErrorMessage = "Date of Birth is required")]
        public DateOnly DateOfBirth { get; set; }

        public string? Address { get; set; }


        public RegisterEmployeeDto()
        {
        }

        public Person GetPersonEntity()
        {
            TimeOnly time = TimeOnly.MinValue;
            var person = new Person()
            {
                Firstname = Firstname,
                Lastname = Lastname,
                DateOfBirth = DateOfBirth.ToDateTime(time),
                Address = Address ?? string.Empty,
                FaceImage = new byte[500]
            };
            return person;

        }

    }
}
