using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Domain.Constants;

namespace thefoodystore.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CustomerId { get; set; }
        public User Customer { get; set; } = null!;

        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        public string IdempotencyKey { get; set; } = string.Empty;
        public string DeliveryAddressSnapshot { get; set; } = string.Empty;
        public string Status { get; set; } = OrderStatuses.Placed;

        public decimal SubtotalAmount { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
