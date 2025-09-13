using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IAccountGroupRepository
    {
        Task<AccountGroup?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<AccountGroup>> GetAllAsync(CancellationToken ct = default);
        Task<int> CreateAsync(AccountGroup entity, CancellationToken ct = default);
        Task UpdateAsync(AccountGroup entity, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
