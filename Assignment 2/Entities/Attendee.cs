using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2.Entities
{
    public class Attendee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public Address HomeAddress { get; set; } = null!;

        public Badge? Badge { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
