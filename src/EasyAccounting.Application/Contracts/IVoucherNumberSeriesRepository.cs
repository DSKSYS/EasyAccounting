using EasyAccounting.Domain.Entities;

namespace EasyAccounting.Application.Contracts
{
    public interface IVoucherNumberSeriesRepository
    {
        Task<VoucherNumberSeries?> GetByIdAsync(int seriesId, CancellationToken ct = default);
        Task<VoucherNumberSeries?> GetByCompanyAndVoucherTypeAsync(int companyId, int voucherTypeId, CancellationToken ct = default);

        /// <summary>
        /// Atomically allocate the next number in the series and return the series object plus allocated number.
        /// This method performs the increment / reset inside a DB transaction to avoid races.
        /// </summary>
        Task<(VoucherNumberSeries Series, int AllocatedNumber)> AllocateNextAsync(int seriesId, CancellationToken ct = default);
    }
}
