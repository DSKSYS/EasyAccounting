using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IVoucherDetailRepository
    {
        Task<VoucherDetail?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<VoucherDetail>> GetAllAsync(CancellationToken ct = default);
        Task<int> CreateAsync(VoucherDetail entity, CancellationToken ct = default);
        Task UpdateAsync(VoucherDetail entity, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
