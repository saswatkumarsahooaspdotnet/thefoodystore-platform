using System;
using System.Collections.Generic;
using System.Text;

namespace thefoodystore.Domain.Entities
{
    public class MenuCategory
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        public string Name { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.Now;

        public ICollection<MenuItem> Items { get; set; } = new List<MenuItem>();

    }
}
