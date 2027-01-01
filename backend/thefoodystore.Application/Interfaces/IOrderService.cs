using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;

namespace thefoodystore.Application.Interfaces
{
    public interface IOrderService
    {
        Task<ServiceResult<OrderDto>> PlaceOrderAsync(Guid customerId, PlaceOrderRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(Guid customerId, CancellationToken cancellationToken = default);
        Task<ServiceResult<OrderDto>> GetOrderByIdAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default);
    }
}
