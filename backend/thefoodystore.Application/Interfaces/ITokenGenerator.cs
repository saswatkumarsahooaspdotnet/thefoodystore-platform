using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Domain.Entities;

namespace thefoodystore.Application.Interfaces
{
    public interface ITokenGenerator
    {
        (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user, IReadOnlyList<string> roles);
        string GenerateRefreshToken();
        string HashToken(string rawToken);
    }
}
