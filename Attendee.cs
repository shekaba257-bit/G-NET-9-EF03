using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_EFcore
{
    internal class Attendee
    {
        public int AttendeeId { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

        public Address Address { get; set; }

        public Badge Badge { get; set; }

        public ICollection<Registration> Registrations { get; set; }
    }
}
