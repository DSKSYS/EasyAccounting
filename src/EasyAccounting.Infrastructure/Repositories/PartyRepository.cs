using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class PartyRepository : IPartyRepository
    {
        private readonly IDbConnectionFactory _dbFactory;
        public PartyRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<int> CreateAsync(Party entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide INSERT SQL based on your schema
            using var conn = _dbFactory.CreateConnection();
            // implement real insert
            return await Task.FromResult(0);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync($"DELETE FROM Party WHERE PartyId = @Id", new { Id = id });
        }

        public async Task<IEnumerable<Party>> GetAllAsync(CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<Party>("SELECT * FROM Party");
        }

        public async Task<Party?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<Party>("SELECT * FROM Party WHERE PartyId = @Id", new { Id = id });
        }

        public async Task UpdateAsync(Party entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide UPDATE SQL
            using var conn = _dbFactory.CreateConnection();
            // implement real update
            await Task.CompletedTask;
        }
    }
}
