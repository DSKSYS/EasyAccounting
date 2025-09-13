using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Infrastructure
{
    public interface IVoucherNumberService
    {
        /// <summary>
        /// Get the next formatted voucher number for given company + voucherType.
        /// It finds the series, atomically allocates the next numeric part, and returns the formatted voucher number.
        /// </summary>
        Task<string> GetNextVoucherNumberAsync(int companyId, int voucherTypeId, CancellationToken ct = default);
    }
}