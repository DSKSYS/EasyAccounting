using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class VoucherNumberSeriesRepository : IVoucherNumberSeriesRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public VoucherNumberSeriesRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<VoucherNumberSeries?> GetByIdAsync(int seriesId, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<VoucherNumberSeries>(
                "SELECT * FROM VoucherNumberSeries WHERE SeriesId = @Id",
                new { Id = seriesId });
        }

        public async Task<VoucherNumberSeries?> GetByCompanyAndVoucherTypeAsync(int companyId, int voucherTypeId, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<VoucherNumberSeries>(
                "SELECT * FROM VoucherNumberSeries WHERE CompanyId = @CompanyId AND VoucherTypeId = @VoucherTypeId",
                new { CompanyId = companyId, VoucherTypeId = voucherTypeId });
        }

        /// <summary>
        /// Atomically allocate the next number in the series and return series + allocated number.
        /// Uses row-level update locking to avoid races. Works on SQL Server.
        /// </summary>
        public async Task<(VoucherNumberSeries Series, int AllocatedNumber)> AllocateNextAsync(int seriesId, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                // select with update lock so concurrent allocators wait
                var series = await conn.QuerySingleOrDefaultAsync<VoucherNumberSeries>(
                    "SELECT SeriesId, CompanyId, VoucherTypeId, Prefix, LastNumber, NumberLength, YearlyReset, LastResetYear " +
                    "FROM VoucherNumberSeries WITH (UPDLOCK, ROWLOCK) WHERE SeriesId = @SeriesId",
                    new { SeriesId = seriesId }, tran);

                if (series == null)
                    throw new InvalidOperationException($"VoucherNumberSeries {seriesId} not found.");

                var nowYear = DateTime.UtcNow.Year;
                int allocated;

                if (series.YearlyReset && (series.LastResetYear == null || series.LastResetYear != nowYear))
                {
                    // reset and set LastNumber = 1
                    allocated = 1;
                    const string resetSql = @"
UPDATE VoucherNumberSeries
SET LastNumber = @LastNumber, LastResetYear = @Year
WHERE SeriesId = @SeriesId";
                    await conn.ExecuteAsync(resetSql, new { LastNumber = allocated, Year = nowYear, SeriesId = seriesId }, tran);
                }
                else
                {
                    // increment
                    allocated = series.LastNumber + 1;
                    const string incSql = @"
UPDATE VoucherNumberSeries
SET LastNumber = @LastNumber
WHERE SeriesId = @SeriesId";
                    await conn.ExecuteAsync(incSql, new { LastNumber = allocated, SeriesId = seriesId }, tran);
                }

                // commit and return
                tran.Commit();

                // update the object to reflect allocated value (so caller can format)
                series.LastNumber = allocated;
                series.LastResetYear = series.YearlyReset ? nowYear : series.LastResetYear;

                return (series, allocated);
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
