using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;
using System.Text;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class VoucherRepository : IVoucherRepository
    {
        private readonly IDbConnectionFactory _dbFactory;
        public VoucherRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<Voucher?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            var v = await conn.QuerySingleOrDefaultAsync<Voucher>("SELECT * FROM Voucher WHERE VoucherId = @Id", new { Id = id });
            if (v == null) return null;
            var details = await conn.QueryAsync<VoucherDetail>("SELECT * FROM VoucherDetail WHERE VoucherId = @VoucherId ORDER BY VoucherDetailId", new { VoucherId = id });
            v.Details = details.ToList();
            return v;
        }

        public async Task<int> CreateAsync(Voucher voucher, IEnumerable<VoucherDetail> details, CancellationToken ct = default)
        {
            var insertVoucher = @"INSERT INTO Voucher (CompanyId, VoucherTypeId, VoucherNumber, VoucherDate, ShortNarration, TotalAmount, FinancialYearId)
VALUES (@CompanyId, @VoucherTypeId, @VoucherNumber, @VoucherDate, @ShortNarration, @TotalAmount, @FinancialYearId);
SELECT CAST(SCOPE_IDENTITY() as int);";

            var insertDetail = @"INSERT INTO VoucherDetail (VoucherId, AccountId, Amount, EntryType, PartyId, Narration) 
VALUES (@VoucherId, @AccountId, @Amount, @EntryType, @PartyId, @Narration);";

            using var conn = _dbFactory.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                // note: we do not pass ct into Dapper calls here (Dapper overloads may not accept CT)
                var voucherId = await conn.ExecuteScalarAsync<int>(insertVoucher, voucher, tran);
                foreach (var d in details)
                {
                    var p = new
                    {
                        VoucherId = voucherId,
                        AccountId = d.AccountId,
                        Amount = d.Amount,
                        EntryType = d.EntryType,
                        PartyId = d.PartyId,
                        Narration = d.Narration
                    };
                    await conn.ExecuteAsync(insertDetail, p, tran);
                }
                tran.Commit();
                return voucherId;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Update voucher header and replace details. Operation is transactional.
        /// Assumes voucher.VoucherId is set to an existing voucher id.
        /// </summary>
        public async Task UpdateAsync(Voucher voucher, IEnumerable<VoucherDetail> details, CancellationToken ct = default)
        {
            var updateVoucherSql = @"
UPDATE Voucher
SET CompanyId = @CompanyId,
    VoucherTypeId = @VoucherTypeId,
    VoucherNumber = @VoucherNumber,
    VoucherDate = @VoucherDate,
    ShortNarration = @ShortNarration,
    TotalAmount = @TotalAmount,
    FinancialYearId = @FinancialYearId
WHERE VoucherId = @VoucherId;
";

            var deleteDetailsSql = @"DELETE FROM VoucherDetail WHERE VoucherId = @VoucherId;";

            var insertDetailSql = @"INSERT INTO VoucherDetail (VoucherId, AccountId, Amount, EntryType, PartyId, Narration)
VALUES (@VoucherId, @AccountId, @Amount, @EntryType, @PartyId, @Narration);";

            using var conn = _dbFactory.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                // Update header
                await conn.ExecuteAsync(updateVoucherSql, new
                {
                    voucher.CompanyId,
                    voucher.VoucherTypeId,
                    voucher.VoucherNumber,
                    voucher.VoucherDate,
                    voucher.ShortNarration,
                    voucher.TotalAmount,
                    voucher.FinancialYearId,
                    VoucherId = voucher.VoucherId
                }, tran);

                // Replace details: delete then insert
                await conn.ExecuteAsync(deleteDetailsSql, new { VoucherId = voucher.VoucherId }, tran);

                foreach (var d in details)
                {
                    var p = new
                    {
                        VoucherId = voucher.VoucherId,
                        AccountId = d.AccountId,
                        Amount = d.Amount,
                        EntryType = d.EntryType,
                        PartyId = d.PartyId,
                        Narration = d.Narration
                    };
                    await conn.ExecuteAsync(insertDetailSql, p, tran);
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Hard-delete a voucher and its details in a transaction.
        /// If you prefer soft-delete, change to set a flag on Voucher instead.
        /// </summary>
        public async Task DeleteAsync(int voucherId, CancellationToken ct = default)
        {
            const string deleteDetailsSql = "DELETE FROM VoucherDetail WHERE VoucherId = @VoucherId;";
            const string deleteVoucherSql = "DELETE FROM Voucher WHERE VoucherId = @VoucherId;";

            using var conn = _dbFactory.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                await conn.ExecuteAsync(deleteDetailsSql, new { VoucherId = voucherId }, tran);
                await conn.ExecuteAsync(deleteVoucherSql, new { VoucherId = voucherId }, tran);
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Get vouchers with optional filters and optional paging. Loads voucher details for returned vouchers.
        /// </summary>
        public async Task<IEnumerable<Voucher>> GetAllAsync(
            int? companyId = null,
            int? voucherTypeId = null,
            DateTime? from = null,
            DateTime? to = null,
            int? page = null,
            int? pageSize = null,
            CancellationToken ct = default)
        {
            var sqlBuilder = new StringBuilder();
            var sqlParams = new DynamicParameters();

            sqlBuilder.AppendLine("SELECT VoucherId, CompanyId, VoucherTypeId, VoucherNumber, VoucherDate, ShortNarration, TotalAmount, FinancialYearId");
            sqlBuilder.AppendLine("FROM Voucher");
            sqlBuilder.AppendLine("WHERE 1 = 1");

            if (companyId.HasValue)
            {
                sqlBuilder.AppendLine("AND CompanyId = @CompanyId");
                sqlParams.Add("CompanyId", companyId.Value);
            }

            if (voucherTypeId.HasValue)
            {
                sqlBuilder.AppendLine("AND VoucherTypeId = @VoucherTypeId");
                sqlParams.Add("VoucherTypeId", voucherTypeId.Value);
            }

            if (from.HasValue)
            {
                sqlBuilder.AppendLine("AND VoucherDate >= @From");
                sqlParams.Add("From", from.Value.Date);
            }

            if (to.HasValue)
            {
                // include entire 'to' day by adding one day and doing < next day (optional). Here we use <=.
                sqlBuilder.AppendLine("AND VoucherDate <= @To");
                sqlParams.Add("To", to.Value.Date.AddDays(1).AddTicks(-1));
            }

            sqlBuilder.AppendLine("ORDER BY VoucherDate DESC, VoucherId DESC");

            // paging (optional)
            if (page.HasValue && pageSize.HasValue && page > 0 && pageSize > 0)
            {
                // OFFSET/FETCH requires ORDER BY (we already have it)
                var offset = (page.Value - 1) * pageSize.Value;
                sqlBuilder.AppendLine($"OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY");
                sqlParams.Add("Offset", offset);
                sqlParams.Add("PageSize", pageSize.Value);
            }

            using var conn = _dbFactory.CreateConnection();

            // Query vouchers
            var voucherSql = sqlBuilder.ToString();
            var vouchers = (await conn.QueryAsync<Voucher>(voucherSql, sqlParams)).ToList();

            if (!vouchers.Any())
                return vouchers;

            // Load details for the selected vouchers
            var ids = vouchers.Select(v => v.VoucherId).ToArray();
            var detailSql = @"
SELECT VoucherDetailId, VoucherId, AccountId, Amount, EntryType, PartyId, Narration
FROM VoucherDetail
WHERE VoucherId IN @Ids
ORDER BY VoucherDetailId;
";

            var details = await conn.QueryAsync<VoucherDetail>(detailSql, new { Ids = ids });

            // Map details to vouchers
            var detailsByVoucher = details.GroupBy(d => d.VoucherId).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var v in vouchers)
            {
                detailsByVoucher.TryGetValue(v.VoucherId, out var list);
                v.Details = list ?? new List<VoucherDetail>();
            }

            return vouchers;
        }




    }
}
