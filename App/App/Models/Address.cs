using System;

namespace App.Models
{
    /// <summary>
    /// A user's postal address.
    /// </summary>
    public class Address
    {
        public Guid Id { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Street { get; set; }

        /// <summary>
        /// Returns the address as "street, city, country".
        /// </summary>
        public override string ToString()
        {
            return string.Join(", ", new[] { Street, City, Country });
        }
    }
}
