using System;

namespace App.Models
{
    // A user's postal address
    public class Address
    {
        public Guid Id { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Street { get; set; }

        public override string ToString()
        {
            return string.Join(", ", new[] { Street, City, Country });
        }
    }
}
