using System;
using System.Collections.Generic;
using System.Text;

namespace thefoodystore.Domain.Entities
{
    public class MenuItem
    {
        public int Id { get; set; }
        public int MenuCategoryId { get; set; }
        public MenuCategory MenuCategory { get; set; } = null!;

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsVegetarian { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.Now;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.Now;
    }
}
