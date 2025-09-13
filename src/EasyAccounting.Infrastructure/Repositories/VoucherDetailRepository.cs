using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class VoucherDetailRepository : IVoucherDetailRepository
    {
        private readonly IDbConnectionFactory _dbFactory;
        public VoucherDetailRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<int> CreateAsync(VoucherDetail entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide INSERT SQL based on your schema
            using var conn = _dbFactory.CreateConnection();
            // implement real insert
            return await Task.FromResult(0);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync($"DELETE FROM VoucherDetail WHERE VoucherDetailId = @Id", new { Id = id });
        }

        public async Task<IEnumerable<VoucherDetail>> GetAllAsync(CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<VoucherDetail>("SELECT * FROM VoucherDetail");
        }

        public async Task<VoucherDetail?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<VoucherDetail>("SELECT * FROM VoucherDetail WHERE VoucherDetailId = @Id", new { Id = id });
        }

        public async Task UpdateAsync(VoucherDetail entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide UPDATE SQL
            using var conn = _dbFactory.CreateConnection();
            // implement real update
            await Task.CompletedTask;
        }
    }
}
