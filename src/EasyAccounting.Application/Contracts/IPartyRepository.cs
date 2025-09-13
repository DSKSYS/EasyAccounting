using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IPartyRepository
    {
        Task<Party?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Party>> GetAllAsync(CancellationToken ct = default);
        Task<int> CreateAsync(Party entity, CancellationToken ct = default);
        Task UpdateAsync(Party entity, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
