using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace thefoodystore.Application.DTOs
{
    public record AddressDto(int Id, string Label, string Line1, string City, string PostalCode, bool IsDefault);
    public record CreateAddressRequest(
        [Required, MaxLength(50)] string Label,
        [Required, MaxLength(200)] string Line1,
        [Required, MaxLength(80)] string City,
        [Required, MaxLength(20)] string PostalCode,
        bool IsDefault = false);
}
