using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class TransactionLogRepository : ITransactionLogRepository
    {
        private readonly IDbConnectionFactory _dbFactory;
        public TransactionLogRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<int> CreateAsync(TransactionLog entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide INSERT SQL based on your schema
            using var conn = _dbFactory.CreateConnection();
            // implement real insert
            return await Task.FromResult(0);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync($"DELETE FROM TransactionLog WHERE TransactionLogId = @Id", new { Id = id });
        }

        public async Task<IEnumerable<TransactionLog>> GetAllAsync(CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<TransactionLog>("SELECT * FROM TransactionLog");
        }

        public async Task<TransactionLog?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<TransactionLog>("SELECT * FROM TransactionLog WHERE TransactionLogId = @Id", new { Id = id });
        }

        public async Task UpdateAsync(TransactionLog entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide UPDATE SQL
            using var conn = _dbFactory.CreateConnection();
            // implement real update
            await Task.CompletedTask;
        }
    }
}
