using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class VoucherTypeRepository : IVoucherTypeRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public VoucherTypeRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<int> CreateAsync(VoucherType entity, CancellationToken ct = default)
        {
            const string sql = @"
INSERT INTO VoucherType (Name, ShortCode, IsSystem)
VALUES (@Name, @ShortCode, @IsSystem);
SELECT CAST(SCOPE_IDENTITY() as int);
";
            using var conn = _dbFactory.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync("DELETE FROM VoucherType WHERE VoucherTypeId = @Id", new { Id = id });
        }

        public async Task<IEnumerable<VoucherType>> GetAllAsync(CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<VoucherType>("SELECT * FROM VoucherType ORDER BY Name");
        }

        public async Task<VoucherType?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<VoucherType>("SELECT * FROM VoucherType WHERE VoucherTypeId = @Id", new { Id = id });
        }

        public async Task<VoucherType?> GetByShortCodeAsync(string shortCode, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<VoucherType>("SELECT * FROM VoucherType WHERE ShortCode = @ShortCode", new { ShortCode = shortCode });
        }

        public async Task UpdateAsync(VoucherType entity, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE VoucherType
SET Name = @Name,
    ShortCode = @ShortCode,
    IsSystem = @IsSystem
WHERE VoucherTypeId = @VoucherTypeId;
";
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync(sql, entity);
        }
    }
}
