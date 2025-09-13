using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class AppUserRepository : IAppUserRepository
    {
        private readonly IDbConnectionFactory _dbFactory;
        public AppUserRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<int> CreateAsync(AppUser entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide INSERT SQL based on your schema
            using var conn = _dbFactory.CreateConnection();
            // implement real insert
            return await Task.FromResult(0);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync($"DELETE FROM AppUser WHERE AppUserId = @Id", new { Id = id });
        }

        public async Task<IEnumerable<AppUser>> GetAllAsync(CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<AppUser>("SELECT * FROM AppUser");
        }

        public async Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<AppUser>("SELECT * FROM AppUser WHERE AppUserId = @Id", new { Id = id });
        }

        public async Task UpdateAsync(AppUser entity, CancellationToken ct = default)
        {
            var sql = ""; // TODO: provide UPDATE SQL
            using var conn = _dbFactory.CreateConnection();
            // implement real update
            await Task.CompletedTask;
        }
    }
}
