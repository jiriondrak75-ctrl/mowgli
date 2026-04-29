using Mowgli.Core.DTOs.Users;
using Mowgli.Core.Entities;

namespace Mowgli.Core.Interfaces;

public interface IUserService
{
    Task<(IEnumerable<UserListItem> Items, int Total)> GetAllAsync(int page, int pageSize, string? search);
    Task<User?> GetByIdAsync(int id);
    Task<User> CreateAsync(User user, string password);
    Task<User?> UpdateAsync(User user);
    Task<bool> SetActiveAsync(int id, bool active);
    Task<string> ResetPasswordAsync(int id);
}
