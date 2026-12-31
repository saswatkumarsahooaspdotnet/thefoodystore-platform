using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services
{
    public class AddressService : IAddressService
    {
        private readonly AppDbContext _db;

        public AddressService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<AddressDto>> CreateAddressAsync(Guid userId, CreateAddressRequest request, CancellationToken cancellationToken = default)
        {
            var existing = await _db.Addresses.Where(a => a.UserId == userId).ToListAsync(cancellationToken);

            var makeDefault = request.IsDefault || existing.Count() == 0;

            if (makeDefault)
            {
                foreach(var item in existing.Where(a => a.IsDefault))
                {
                    item.IsDefault = false;
                    item.UpdatedAtUtc = DateTime.Now;
                }
            }

            var now = DateTime.Now;
            var address = new Address
            {
                UserId = userId,
                Label = request.Label.Trim(),
                Line1 = request.Line1.Trim(),
                City = request.City.Trim(),
                PostalCode = request.PostalCode.Trim(),
                IsDefault = makeDefault,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            _db.Addresses.Add(address);
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult<AddressDto>.Ok(new AddressDto(address.Id, address.Label, address.Line1, address.City, address.PostalCode, address.IsDefault));
        }

        public async Task<ServiceResult<bool>> DeleteAddressAsync(Guid userId, int addressId, CancellationToken cancellationToken = default)
        {
            var address = await _db.Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId, cancellationToken);
            if(address is null)
            {
                return ServiceResult<bool>.Fail("Address Not Found", 404);
            }

            _db.Addresses.Remove(address);
            await _db.SaveChangesAsync(cancellationToken);
            return ServiceResult<bool>.Ok(true);
        }

        public async Task<IReadOnlyList<AddressDto>> GetMyAddressesAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _db.Addresses.AsNoTracking().Where(a => a.UserId == userId).OrderByDescending(a => a.IsDefault).ThenByDescending(a => a.CreatedAtUtc).Select(a => new AddressDto(a.Id, a.Label, a.Line1, a.City, a.PostalCode, a.IsDefault)).ToListAsync(cancellationToken);
        }

        public async Task<ServiceResult<bool>> SetDefaultAsync(Guid userId, int addressId, CancellationToken cancellationToken = default)
        {
            var addresses = await _db.Addresses.Where(a => a.UserId == userId).ToListAsync(cancellationToken);
            var target = addresses.FirstOrDefault(a => a.Id == addressId);

            if(target is null)
            {
                return ServiceResult<bool>.Fail("Address not found", 404);
            }

            foreach (var item in addresses)
            {
                item.IsDefault = item.Id == addressId;
                item.UpdatedAtUtc = DateTime.Now;
            }

            await _db.SaveChangesAsync(cancellationToken);
            return ServiceResult<bool>.Ok(true);
        }
    }
}
