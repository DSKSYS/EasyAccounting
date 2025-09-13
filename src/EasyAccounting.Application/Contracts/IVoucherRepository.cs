using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IVoucherRepository
    {
        Task<Voucher?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<Voucher>> GetAllAsync(int? companyId = null,
            int? voucherTypeId = null,
            DateTime? from = null,
            DateTime? to = null,
            int? page = null,
            int? pageSize = null, CancellationToken ct = default);
        Task<int> CreateAsync(Voucher voucher, IEnumerable<VoucherDetail> details, CancellationToken ct = default);
        Task UpdateAsync(Voucher entity, IEnumerable<VoucherDetail> voucherdetails, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
