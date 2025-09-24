using System.ComponentModel.DataAnnotations.Schema;

namespace MobileApi.Entities
{
    public class Person
    {

        public int Id { get; set; }

        public string Firstname { get; set; }

        public string Lastname { get; set; }

        [NotMapped]
        public string Name
        {
            get
            {
                return string.Concat(Firstname, " ", Lastname);
            }
        }


        public DateTime DateOfBirth { get; set; }

        [NotMapped]
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;

                if (DateOfBirth.Date > today.AddYears(-age)) age--;

                return age;
            }
        }

        public string Address { get; set; }

        public byte[] FaceImage { get; set; }



        public User User { get; set; }

        public ICollection<PersonSign> PersonSigns { get; set; }

    }
}
