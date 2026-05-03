using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Assignment_2.Entities
{
    [Table("Organizers")]
    public class Organizer
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = null;
        [MaxLength(200)]
        public string? CompanyName { get; set; }
        public bool IsVerified { get; set; } = false;
        public OrganizerProfile? Profile { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
