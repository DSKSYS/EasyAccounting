using EasyAccounting.Application.Dtos;
using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Infrastructure
{
    public interface IVoucherService
    {
        /// <summary>
        /// Create a Journal Entry voucher (validates debits == credits).
        /// Returns created VoucherId.
        /// </summary>
        Task<int> CreateJournalEntryAsync(CreateVoucherDto dto, CancellationToken ct = default);

        /// <summary>
        /// Create a Receipt voucher (validates debits == credits).
        /// </summary>
        Task<int> CreateReceiptAsync(CreateVoucherDto dto, CancellationToken ct = default);

        /// <summary>
        /// Create a Payment voucher (validates debits == credits).
        /// </summary>
        Task<int> CreatePaymentAsync(CreateVoucherDto dto, CancellationToken ct = default);

        /// <summary>
        /// Generic create where voucherTypeId can be provided or resolved by shortCode.
        /// </summary>
        Task<int> CreateAsync(CreateVoucherDto dto, int? voucherTypeId = null, string? voucherTypeShortCode = null, CancellationToken ct = default);
    }
}
