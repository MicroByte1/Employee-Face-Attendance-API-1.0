using MobileApi.Entities;

namespace MobileApi.Models
{
    public class PersonModel
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string? Name { get; set; }

        public DateTime DateOfBirth { get; set; }

        public int? Age { get; set; }

        public string Address { get; set; }

        public byte[]? FaceImage { get; set; }

        public IFormFile? Img { get; set; }



        public PersonModel()
        {
            FaceImage = new byte[0];
        }


        public PersonModel(Person entity, User user)
        {
            Id = entity.Id;
            Username = user?.UserName;
            FirstName = entity.Firstname;
            LastName = entity.Lastname;
            Name = entity.Name;
            Age = entity.Age;
            Address = entity.Address;
            FaceImage = entity.FaceImage;
            DateOfBirth = entity.DateOfBirth;

        }



        public Person GetEntity()
        {
            return new Person
            {
                Id = Id,
                Firstname = FirstName,
                Lastname = LastName,
                DateOfBirth = DateOfBirth,
                Address = Address
            };
        }

    }
}
