using System.ComponentModel.DataAnnotations;

namespace thefoodystore.Application.DTOs;

public record PlaceOrderItemRequest(
    [Range(1, int.MaxValue)] int MenuItemId,
    [Range(1, 50)] int Quantity);

public record PlaceOrderRequest(
    [Range(1, int.MaxValue)] int RestaurantId,
    [Range(1, int.MaxValue)] int AddressId,
    [Required, MaxLength(100)] string IdempotencyKey,
    [Required, MinLength(1)] IReadOnlyList<PlaceOrderItemRequest> Items);

public record OrderItemDto(
    int MenuItemId,
    string ItemName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public record OrderDto(
    Guid Id,
    int RestaurantId,
    string RestaurantName,
    string DeliveryAddress,
    string Status,
    decimal SubtotalAmount,
    decimal DeliveryFee,
    decimal TaxAmount,
    decimal TotalAmount,
    DateTime CreatedAtUtc,
    IReadOnlyList<OrderItemDto> Items);