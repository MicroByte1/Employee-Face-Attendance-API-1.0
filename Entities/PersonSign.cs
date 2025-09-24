using System.ComponentModel.DataAnnotations.Schema;

namespace MobileApi.Entities
{
    public class PersonSign
    {

        public int Id { get; set; }
        public int PersonId { get; set; }
        [ForeignKey(nameof(PersonId))]
        public Person Person { get; set; }

        public DateTime SignTime { get; set; }
    }
}
