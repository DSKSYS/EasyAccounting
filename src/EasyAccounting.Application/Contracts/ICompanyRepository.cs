using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Company>> GetAllAsync(CancellationToken ct = default);
        Task<int> CreateAsync(Company entity, CancellationToken ct = default);
        Task UpdateAsync(Company entity, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
