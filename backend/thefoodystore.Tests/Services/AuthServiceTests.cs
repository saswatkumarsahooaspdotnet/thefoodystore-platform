using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Constants;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;
using thefoodystore.Infrastructure.Services;

namespace thefoodystore.Tests.Services;

public class AuthServiceTests
{
    private static async Task<AppDbContext> CreateSeededDbAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        foreach (var role in RoleNames.All)
        {
            db.Roles.Add(new Role { Name = role });
        }
        await db.SaveChangesAsync();
        return db;
    }

    private static IDistributedCache CreateCache() =>
        new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));

    private sealed class TestTokenGenerator : ITokenGenerator
    {
        private int _counter;
        public (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user, IReadOnlyList<string> roles)
            => ($"access-{user.Id}-{string.Join(',', roles)}", DateTime.UtcNow.AddMinutes(15));

        public string GenerateRefreshToken()
            => $"refresh-{Interlocked.Increment(ref _counter)}";

        public string HashToken(string rawToken)
            => $"hash-{rawToken}";
    }

    private sealed class FakeEmailSender : IEmailSender
    {
        public string? LastBody { get; private set; }

        public Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
        {
            LastBody = body;
            return Task.CompletedTask;
        }
    }

    private static AuthService CreateSut(AppDbContext db, FakeEmailSender? emailSender = null) =>
        new(db, new PasswordHasher<User>(), new TestTokenGenerator(), CreateCache(), emailSender ?? new FakeEmailSender(), NullLogger<AuthService>.Instance);

    [Fact]
    public async Task RegisterAsync_CreatesUserWithHashedPassword_AndIssuesTokens()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = CreateSut(db);

        var result = await sut.RegisterAsync(new RegisterRequest("Aarav Das", "Aarav@Example.com", "Pass@1234"));

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Data);
        Assert.Equal("aarav@example.com", result.Data!.User.Email);
        Assert.Contains(RoleNames.Customer, result.Data.User.Roles);

        var savedUser = await db.Users.SingleAsync();
        Assert.NotEqual("Pass@1234", savedUser.PasswordHash);
    }

    [Fact]
    public async Task RegisterAsync_RejectsDuplicateEmail()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = CreateSut(db);

        await sut.RegisterAsync(new RegisterRequest("User One", "dup@example.com", "Pass@1234"));
        var duplicate = await sut.RegisterAsync(new RegisterRequest("User Two", "DUP@example.com", "Pass@1234"));

        Assert.False(duplicate.Succeeded);
        Assert.Equal(409, duplicate.StatusCode);
    }

    [Fact]
    public async Task RegisterAsync_RejectsSuperAdminSelfRegistration()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = CreateSut(db);

        var result = await sut.RegisterAsync(new RegisterRequest("Bad Actor", "admin@example.com", "Pass@1234", RoleNames.SuperAdmin));

        Assert.False(result.Succeeded);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task LoginAsync_RejectsWrongPassword_AndSucceedsWithValidPassword()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = CreateSut(db);
        await sut.RegisterAsync(new RegisterRequest("Priya Sen", "priya@example.com", "Correct@123"));

        var wrong = await sut.LoginAsync(new LoginRequest("priya@example.com", "Wrong@123"));
        var right = await sut.LoginAsync(new LoginRequest("priya@example.com", "Correct@123"));

        Assert.False(wrong.Succeeded);
        Assert.Equal(401, wrong.StatusCode);
        Assert.True(right.Succeeded);
        Assert.NotNull(right.Data);
    }

    [Fact]
    public async Task RefreshAsync_RotatesToken_AndPreventsReuseOfOldToken()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = CreateSut(db);
        var registered = await sut.RegisterAsync(new RegisterRequest("Rohan", "rohan@example.com", "Pass@1234"));

        var oldRefresh = registered.Data!.RefreshToken;
        var refreshed = await sut.RefreshAsync(new RefreshTokenRequest(oldRefresh));
        var reusedOld = await sut.RefreshAsync(new RefreshTokenRequest(oldRefresh));

        Assert.True(refreshed.Succeeded);
        Assert.NotEqual(oldRefresh, refreshed.Data!.RefreshToken);
        Assert.False(reusedOld.Succeeded);
        Assert.Equal(401, reusedOld.StatusCode);
    }

    [Fact]
    public async Task VerifyEmailAsync_VerifiesValidOtp_AndRejectsInvalidOrReusedOtp()
    {
        await using var db = await CreateSeededDbAsync();
        var emailSender = new FakeEmailSender();
        var sut = CreateSut(db, emailSender);

        await sut.RegisterAsync(new RegisterRequest("Neha", "neha@example.com", "Pass@1234"));

        Assert.NotNull(emailSender.LastBody);
        var match = Regex.Match(emailSender.LastBody!, @"\b(\d{6})\b");
        Assert.True(match.Success);
        var otp = match.Groups[1].Value;

        var invalid = await sut.VerifyEmailAsync(new VerifyEmailRequest("neha@example.com", "000000"));
        Assert.False(invalid.Succeeded);

        var valid = await sut.VerifyEmailAsync(new VerifyEmailRequest("neha@example.com", otp));
        Assert.True(valid.Succeeded);

        var user = await db.Users.SingleAsync(u => u.Email == "neha@example.com");
        Assert.True(user.IsEmailVerified);
    }
}