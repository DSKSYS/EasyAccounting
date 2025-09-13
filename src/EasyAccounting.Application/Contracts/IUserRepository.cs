using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IUserRepository
    {
        Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct = default);
        Task<IEnumerable<AppUser>> GetAllAsync(CancellationToken ct = default);

        /// <summary>
        /// Creates a user and returns the newly created UserId (identity).
        /// Password must already be hashed by the caller.
        /// </summary>
        Task<int> CreateAsync(AppUser user, CancellationToken ct = default);

        Task UpdateAsync(AppUser user, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
