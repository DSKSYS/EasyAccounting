using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IAccountRepository
    {
        Task<Account?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Account>> GetAllAsync(CancellationToken ct = default);
        Task<int> CreateAsync(Account entity, CancellationToken ct = default);
        Task UpdateAsync(Account entity, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Account>> GetByCompanyAsync(int companyId, CancellationToken ct = default);
    }
}
