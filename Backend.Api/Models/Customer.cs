
using System;

namespace Backend.Api.Models
{
    public class Customer
    {
        public Guid Id { get; set; }

        public string Firstname { get; set; }

        public string Lastname { get; set; }

        public DateTimeOffset Dob { get; set;}

        public DateTimeOffset CreatedDate { get; set; }

        public DateTimeOffset ModifiedDate { get; set; }

    }
}
