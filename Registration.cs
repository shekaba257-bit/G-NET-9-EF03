using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_EFcore
{
    internal class Registration
    {
        public int RegistrationId { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; }

        public string? Note { get; set; }

        public DateTime RegisteredAt { get; set; }
    }
}
