using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IAppUserRepository
    {
        Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<AppUser>> GetAllAsync(CancellationToken ct = default);
        Task<int> CreateAsync(AppUser entity, CancellationToken ct = default);
        Task UpdateAsync(AppUser entity, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
