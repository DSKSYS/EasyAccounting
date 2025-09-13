using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class AccountGroupRepository : IAccountGroupRepository
    {
        private readonly IDbConnectionFactory _dbFactory;
        public AccountGroupRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<int> CreateAsync(AccountGroup entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide INSERT SQL based on your schema
            using var conn = _dbFactory.CreateConnection();
            // implement real insert
            return await Task.FromResult(0);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync($"DELETE FROM AccountGroup WHERE AccountGroupId = @Id", new { Id = id });
        }

        public async Task<IEnumerable<AccountGroup>> GetAllAsync(CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<AccountGroup>("SELECT * FROM AccountGroup");
        }

        public async Task<AccountGroup?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<AccountGroup>("SELECT * FROM AccountGroup WHERE AccountGroupId = @Id", new { Id = id });
        }

        public async Task UpdateAsync(AccountGroup entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide UPDATE SQL
            using var conn = _dbFactory.CreateConnection();
            // implement real update
            await Task.CompletedTask;
        }
    }
}
