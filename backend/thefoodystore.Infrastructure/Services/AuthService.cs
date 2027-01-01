using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Constants;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services;

public class AuthService : IAuthService
{
    private static readonly TimeSpan OtpTtl = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);
    private const int MaxOtpAttempts = 5;

    private static readonly HashSet<string> SelfRegistrableRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        RoleNames.Customer,
        RoleNames.RestaurantAdmin,
        RoleNames.DeliveryPartner
    };

    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IDistributedCache _cache;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext db, IPasswordHasher<User> passwordHasher,
        ITokenGenerator tokenGenerator,
        IDistributedCache cache,
        IEmailSender emailSender,
        ILogger<AuthService> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _cache = cache;
        _emailSender = emailSender;
        _logger = logger;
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
            IsEmailVerified = false,
            IsActive = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        await _db.SaveChangesAsync(cancellationToken);

        await SendOtpInternalAsync(user.Email, user.FullName, cancellationToken);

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
            new UserProfileDto(existingToken.User.Id, existingToken.User.FullName, existingToken.User.Email, roles, existingToken.User.IsEmailVerified)));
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
        return ServiceResult<UserProfileDto>.Ok(new UserProfileDto(user.Id, user.FullName, user.Email, roles, user.IsEmailVerified));
    }

    public async Task<ServiceResult<bool>> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken);
        if (user is null)
        {
            return ServiceResult<bool>.Fail("Account not found.", 404);
        }

        if (user.IsEmailVerified)
        {
            return ServiceResult<bool>.Ok(true);
        }

        var otpKey = $"otp:verify:{email}";
        var attemptsKey = $"otp:attempts:{email}";

        var storedHash = await _cache.GetStringAsync(otpKey, cancellationToken);
        if (string.IsNullOrEmpty(storedHash))
        {
            return ServiceResult<bool>.Fail("OTP expired or not found. Please request a new one.", 400);
        }

        var attemptsRaw = await _cache.GetStringAsync(attemptsKey, cancellationToken);
        var attempts = int.TryParse(attemptsRaw, out var parsed) ? parsed : 0;
        if (attempts >= MaxOtpAttempts)
        {
            await _cache.RemoveAsync(otpKey, cancellationToken);
            return ServiceResult<bool>.Fail("Too many failed attempts. Please request a new OTP.", 429);
        }

        var submittedHash = _tokenGenerator.HashToken(request.Otp.Trim());
        if (!string.Equals(storedHash, submittedHash, StringComparison.Ordinal))
        {
            await _cache.SetStringAsync(
                attemptsKey,
                (attempts + 1).ToString(),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = OtpTtl },
                cancellationToken);
            return ServiceResult<bool>.Fail("Invalid OTP.", 400);
        }

        user.IsEmailVerified = true;
        user.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        await _cache.RemoveAsync(otpKey, cancellationToken);
        await _cache.RemoveAsync(attemptsKey, cancellationToken);
        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<bool>> ResendOtpAsync(ResendOtpRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive, cancellationToken);
        if (user is null)
        {
            return ServiceResult<bool>.Fail("Account not found.", 404);
        }

        if (user.IsEmailVerified)
        {
            return ServiceResult<bool>.Ok(true);
        }

        var cooldownKey = $"otp:cooldown:{email}";
        if (!string.IsNullOrEmpty(await _cache.GetStringAsync(cooldownKey, cancellationToken)))
        {
            return ServiceResult<bool>.Fail("Please wait 60 seconds before requesting another OTP.", 429);
        }

        await SendOtpInternalAsync(user.Email, user.FullName, cancellationToken);
        await _cache.SetStringAsync(
            cooldownKey,
            "1",
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ResendCooldown },
            cancellationToken);

        return ServiceResult<bool>.Ok(true);
    }

    private async Task SendOtpInternalAsync(string email, string fullName, CancellationToken cancellationToken)
    {
        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var otpHash = _tokenGenerator.HashToken(otp);

        await _cache.SetStringAsync(
            $"otp:verify:{email}",
            otpHash,
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = OtpTtl },
            cancellationToken);

        await _cache.RemoveAsync($"otp:attempts:{email}", cancellationToken);

        var body = $"Hi {fullName},\n\nYour FoodSphere verification OTP is: {otp}\nThis code expires in 10 minutes.\n\nIf you did not register, please ignore this email.";

        try
        {
            await _emailSender.SendAsync(email, "FoodSphere - Verify Your Email", body, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send OTP email to {Email}.", email);
        }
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
            new UserProfileDto(user.Id, user.FullName, user.Email, roles, user.IsEmailVerified));
    }
}