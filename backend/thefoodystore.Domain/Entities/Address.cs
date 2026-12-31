using System;
using System.Collections.Generic;
using System.Text;

namespace thefoodystore.Domain.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string Label { get; set; } = string.Empty;
        public string Line1 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.Now;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.Now;
    }
}
