using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace thefoodystore.Infrastructure.Persistence
{
    public class MongoMenuProfileDocument
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string? Id { get; set; }

        public int MenuItemId { get; set; }
        public int RestaurantId { get; set; }
        public int PrepTimeMinutes { get; set; }
        public string SpiceLevel { get; set; } = "Medium";
        public List<string> Allergens { get; set; } = [];
        public List<MongoCustomizationGroup> CustomizationGroups { get; set; } = [];
        public DateTime UpdatedAtUtc { get; set; } = DateTime.Now;
    }
    public class MongoCustomizationGroup
    {
        public string Name { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public List<MongoCustomizationOption> Options { get; set; } = [];
    }
    public class MongoCustomizationOption
    {
        public string Name { get; set; } = string.Empty;
        [BsonRepresentation(MongoDB.Bson.BsonType.Decimal128)]
        public decimal ExtraPrice { get; set; }
    }
}
