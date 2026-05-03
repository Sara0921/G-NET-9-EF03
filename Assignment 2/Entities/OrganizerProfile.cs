using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2.Entities
{
    [Table("OrganizerProfiles")]
    public class OrganizerProfile
    {
        [Key]
        [ForeignKey("Organizer")]
        public int OrganizerId { get; set; }

        [MaxLength(1000)]
        public string? Biography { get; set; }

        [MaxLength(500)]
        public string? WebsiteUrl { get; set; }

        [MaxLength(500)]
        public string? LogoUrl { get; set; }

        public Organizer Organizer { get; set; } = null!;
    }
}
