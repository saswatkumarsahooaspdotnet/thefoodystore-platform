using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

    [Fact]
    public async Task RegisterAsync_CreatesUserWithHashedPassword_AndIssuesTokens()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = new AuthService(db, new PasswordHasher<User>(), new TestTokenGenerator());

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
        var sut = new AuthService(db, new PasswordHasher<User>(), new TestTokenGenerator());

        await sut.RegisterAsync(new RegisterRequest("User One", "dup@example.com", "Pass@1234"));
        var duplicate = await sut.RegisterAsync(new RegisterRequest("User Two", "DUP@example.com", "Pass@1234"));

        Assert.False(duplicate.Succeeded);
        Assert.Equal(409, duplicate.StatusCode);
    }

    [Fact]
    public async Task RegisterAsync_RejectsSuperAdminSelfRegistration()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = new AuthService(db, new PasswordHasher<User>(), new TestTokenGenerator());

        var result = await sut.RegisterAsync(new RegisterRequest("Bad Actor", "admin@example.com", "Pass@1234", RoleNames.SuperAdmin));

        Assert.False(result.Succeeded);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task LoginAsync_RejectsWrongPassword_AndSucceedsWithValidPassword()
    {
        await using var db = await CreateSeededDbAsync();
        var sut = new AuthService(db, new PasswordHasher<User>(), new TestTokenGenerator());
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
        var sut = new AuthService(db, new PasswordHasher<User>(), new TestTokenGenerator());
        var registered = await sut.RegisterAsync(new RegisterRequest("Rohan", "rohan@example.com", "Pass@1234"));

        var oldRefresh = registered.Data!.RefreshToken;
        var refreshed = await sut.RefreshAsync(new RefreshTokenRequest(oldRefresh));
        var reusedOld = await sut.RefreshAsync(new RefreshTokenRequest(oldRefresh));

        Assert.True(refreshed.Succeeded);
        Assert.NotEqual(oldRefresh, refreshed.Data!.RefreshToken);
        Assert.False(reusedOld.Succeeded);
        Assert.Equal(401, reusedOld.StatusCode);
    }
}