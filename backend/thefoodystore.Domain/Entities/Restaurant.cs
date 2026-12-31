namespace thefoodystore.Domain.Entities;

public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CuisineId { get; set; }
    public Cuisine Cuisine { get; set; } = null!;
    public string City { get; set; } = string.Empty;
    public decimal MinimumOrderAmount { get; set; }
    public bool IsOpen { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public Guid? OwnerUserId { get; set; }
    public User? OwnerUser { get; set; }
}