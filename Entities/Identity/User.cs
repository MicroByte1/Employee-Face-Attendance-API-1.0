using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileApi.Entities
{
    public class User : IdentityUser
    {

        public bool IsAvtive { get; set; }

        public string Name { get; set; }

        public DateTime ExpirationDate { get; set; }


        public int PersonId { get; set; }

        [ForeignKey(nameof(PersonId))]
        public Person Person { get; set; }

    }
}
