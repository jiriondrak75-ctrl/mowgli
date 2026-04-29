using Microsoft.EntityFrameworkCore;
using Mowgli.Core.DTOs.Users;
using Mowgli.Core.Entities;
using Mowgli.Core.Interfaces;
using Mowgli.Infrastructure.Data;

namespace Mowgli.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db) => _db = db;

    public async Task<(IEnumerable<UserListItem> Items, int Total)> GetAllAsync(int page, int pageSize, string? search)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u => u.Email.Contains(search) || u.DisplayName.Contains(search));

        query = query.OrderBy(u => u.Email);
        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserListItem
            {
                Id = u.Id, Email = u.Email, DisplayName = u.DisplayName,
                Role = u.Role, IsActive = u.IsActive, CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<User?> GetByIdAsync(int id) => await _db.Users.FindAsync(id);

    public async Task<User> CreateAsync(User user, string password)
    {
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        user.Email = user.Email.ToLowerInvariant();
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(User user)
    {
        var existing = await _db.Users.FindAsync(user.Id);
        if (existing == null) return null;
        existing.DisplayName = user.DisplayName;
        existing.Role = user.Role;
        existing.IsActive = user.IsActive;
        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> SetActiveAsync(int id, bool active)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return false;
        user.IsActive = active;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<string> ResetPasswordAsync(int id)
    {
        var user = await _db.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        var tempPassword = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12));
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(tempPassword);
        await _db.SaveChangesAsync();
        return tempPassword;
    }
}
