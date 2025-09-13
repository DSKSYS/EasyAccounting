using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IVoucherTypeRepository
    {
        Task<VoucherType?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<VoucherType?> GetByShortCodeAsync(string shortCode, CancellationToken ct = default);
        Task<IEnumerable<VoucherType>> GetAllAsync(CancellationToken ct = default);
        Task<int> CreateAsync(VoucherType entity, CancellationToken ct = default);
        Task UpdateAsync(VoucherType entity, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
