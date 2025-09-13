using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Application.Infrastructure;

namespace EasyAccounting.Application.Services
{
    public class VoucherNumberService : IVoucherNumberService
    {
        private readonly IVoucherNumberSeriesRepository _seriesRepo;

        public VoucherNumberService(IVoucherNumberSeriesRepository seriesRepo)
        {
            _seriesRepo = seriesRepo;
        }

        public async Task<string> GetNextVoucherNumberAsync(int companyId, int voucherTypeId, CancellationToken ct = default)
        {
            var series = await _seriesRepo.GetByCompanyAndVoucherTypeAsync(companyId, voucherTypeId, ct);
            if (series == null)
                throw new InvalidOperationException($"No voucher number series configured for company {companyId} and voucherType {voucherTypeId}.");

            // allocate next number (atomic)
            var (seriesAfterAlloc, allocatedNumber) = await _seriesRepo.AllocateNextAsync(series.SeriesId, ct);

            // build formatted string:
            // prefix + optional year + zero-padded number
            var prefix = seriesAfterAlloc.Prefix ?? string.Empty;
            var yearPart = seriesAfterAlloc.YearlyReset ? DateTime.UtcNow.ToString("yyyy") : string.Empty;
            var numberPart = allocatedNumber.ToString().PadLeft(seriesAfterAlloc.NumberLength > 0 ? seriesAfterAlloc.NumberLength : 6, '0');

            var formatted = $"{prefix}{yearPart}{numberPart}";
            return formatted;
        }
    }
}
