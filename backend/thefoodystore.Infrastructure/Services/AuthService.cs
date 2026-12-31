using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Constants;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services;

public class AuthService : IAuthService
{
    private static readonly HashSet<string> SelfRegistrableRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        RoleNames.Customer,
        RoleNames.RestaurantAdmin,
        RoleNames.DeliveryPartner
    };

    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;

    public AuthService(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        ITokenGenerator tokenGenerator)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken))
        {
            return ServiceResult<AuthResponse>.Fail("An account with this email already exists.", 409);
        }

        var requestedRole = string.IsNullOrWhiteSpace(request.Role)
            ? RoleNames.Customer
            : request.Role.Trim();

        if (!SelfRegistrableRoles.Contains(requestedRole))
        {
            return ServiceResult<AuthResponse>.Fail("Invalid role selection for registration.", 400);
        }

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == requestedRole, cancellationToken);
        if (role is null)
        {
            return ServiceResult<AuthResponse>.Fail("Configured role was not found in database.", 500);
        }

        var now = DateTime.UtcNow;
        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            IsActive = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        await _db.SaveChangesAsync(cancellationToken);

        var authResponse = await IssueTokensAsync(user, [role.Name], cancellationToken);
        return ServiceResult<AuthResponse>.Ok(authResponse);
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null || !user.IsActive)
        {
            return ServiceResult<AuthResponse>.Fail("Invalid email or password.", 401);
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return ServiceResult<AuthResponse>.Fail("Invalid email or password.", 401);
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var authResponse = await IssueTokensAsync(user, roles, cancellationToken);
        return ServiceResult<AuthResponse>.Ok(authResponse);
    }

    public async Task<ServiceResult<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var incomingHash = _tokenGenerator.HashToken(request.RefreshToken);

        var existingToken = await _db.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(rt => rt.TokenHash == incomingHash, cancellationToken);

        if (existingToken is null || !existingToken.IsActive || !existingToken.User.IsActive)
        {
            return ServiceResult<AuthResponse>.Fail("Invalid or expired refresh token.", 401);
        }

        var newRawRefresh = _tokenGenerator.GenerateRefreshToken();
        var newHash = _tokenGenerator.HashToken(newRawRefresh);
        var now = DateTime.UtcNow;

        existingToken.RevokedAtUtc = now;
        existingToken.ReplacedByTokenHash = newHash;

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = existingToken.UserId,
            TokenHash = newHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(7)
        });

        await _db.SaveChangesAsync(cancellationToken);

        var roles = existingToken.User.UserRoles.Select(ur => ur.Role.Name).ToList();
        var (accessToken, expiresAtUtc) = _tokenGenerator.GenerateAccessToken(existingToken.User, roles);

        return ServiceResult<AuthResponse>.Ok(new AuthResponse(
            accessToken,
            newRawRefresh,
            expiresAtUtc,
            new UserProfileDto(existingToken.User.Id, existingToken.User.FullName, existingToken.User.Email, roles)));
    }

    public async Task<ServiceResult<bool>> RevokeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var hash = _tokenGenerator.HashToken(refreshToken);
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == hash, cancellationToken);

        if (token is null || token.RevokedAtUtc is not null)
        {
            return ServiceResult<bool>.Ok(true);
        }

        token.RevokedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<UserProfileDto>> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken);

        if (user is null)
        {
            return ServiceResult<UserProfileDto>.Fail("User not found.", 404);
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        return ServiceResult<UserProfileDto>.Ok(new UserProfileDto(user.Id, user.FullName, user.Email, roles));
    }

    private async Task<AuthResponse> IssueTokensAsync(User user, IReadOnlyList<string> roles, CancellationToken cancellationToken)
    {
        var (accessToken, expiresAtUtc) = _tokenGenerator.GenerateAccessToken(user, roles);
        var rawRefreshToken = _tokenGenerator.GenerateRefreshToken();
        var now = DateTime.UtcNow;

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = _tokenGenerator.HashToken(rawRefreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(7)
        });

        await _db.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            accessToken,
            rawRefreshToken,
            expiresAtUtc,
            new UserProfileDto(user.Id, user.FullName, user.Email, roles));
    }
}