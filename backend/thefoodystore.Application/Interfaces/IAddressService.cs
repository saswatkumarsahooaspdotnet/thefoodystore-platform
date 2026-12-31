using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;

namespace thefoodystore.Application.Interfaces
{
    public interface IAddressService
    {
        Task<IReadOnlyList<AddressDto>> GetMyAddressesAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<ServiceResult<AddressDto>> CreateAddressAsync(Guid userId, CreateAddressRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> SetDefaultAsync(Guid userId, int addressId, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeleteAddressAsync(Guid userId, int addressId, CancellationToken cancellationToken = default);
    }
}
