using System.Data;
using Dapper;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public UserRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        public async Task<int> CreateAsync(AppUser user, CancellationToken ct = default)
        {
            const string sql = @"
INSERT INTO AppUser (Username, PasswordHash, Role, IsActive, CreatedAt)
VALUES (@Username, @PasswordHash, @Role, @IsActive, @CreatedAt);
SELECT CAST(SCOPE_IDENTITY() as int);
";

            using var conn = _dbFactory.CreateConnection();
            // Dapper's ExecuteScalarAsync doesn't accept CancellationToken in all versions;
            // we pass parameters and await the call. If you use a Dapper version with CT support, you can include it.
            var id = await conn.ExecuteScalarAsync<int>(sql, new
            {
                user.Username,
                user.PasswordHash,
                user.Role,
                user.IsActive,
                CreatedAt = user.CreatedAt ?? DateTime.UtcNow
            });

            return id;
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync("DELETE FROM AppUser WHERE UserId = @Id", new { Id = id });
        }

        public async Task<IEnumerable<AppUser>> GetAllAsync(CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<AppUser>("SELECT * FROM AppUser ORDER BY Username");
        }

        public async Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<AppUser>("SELECT * FROM AppUser WHERE UserId = @Id", new { Id = id });
        }

        public async Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct = default)
        {
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<AppUser>("SELECT * FROM AppUser WHERE Username = @Username", new { Username = username });
        }

        public async Task UpdateAsync(AppUser user, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE AppUser
SET Username = @Username,
    PasswordHash = @PasswordHash,
    Role = @Role,
    IsActive = @IsActive
WHERE UserId = @UserId;
";

            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync(sql, new
            {
                user.Username,
                user.PasswordHash,
                user.Role,
                user.IsActive,
                user.UserId
            });
        }
    }
}
