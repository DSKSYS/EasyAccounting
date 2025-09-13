using Dapper;
using System.Data;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Domain.Entities;
using EasyAccounting.Infrastructure.Persistence;

namespace EasyAccounting.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly IDbConnectionFactory _dbFactory;

        public AccountRepository(IDbConnectionFactory dbFactory) => _dbFactory = dbFactory;

        /// <summary>
        /// Returns all accounts in the system (useful for admin endpoints)
        /// </summary>
        public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken ct = default)
        {
            const string sql = @"
SELECT AccountId, AccountGroupId, CompanyId, Code, Name, OpeningBalance, StartDate, EndDate, IsSystem
FROM Account
ORDER BY CompanyId, Code;
";
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<Account>(sql);
        }

        /// <summary>
        /// Get a single account by its primary key.
        /// </summary>
        public async Task<Account?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            const string sql = @"
SELECT AccountId, AccountGroupId, CompanyId, Code, Name, OpeningBalance, StartDate, EndDate, IsSystem
FROM Account
WHERE AccountId = @Id;
";
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<Account>(sql, new { Id = id });
        }

        /// <summary>
        /// Get all accounts for a specific company.
        /// </summary>
        public async Task<IEnumerable<Account>> GetByCompanyAsync(int companyId, CancellationToken ct = default)
        {
            const string sql = @"
SELECT AccountId, AccountGroupId, CompanyId, Code, Name, OpeningBalance, StartDate, EndDate, IsSystem
FROM Account
WHERE CompanyId = @CompanyId
ORDER BY Code;
";
            using var conn = _dbFactory.CreateConnection();
            return await conn.QueryAsync<Account>(sql, new { CompanyId = companyId });
        }

        /// <summary>
        /// Optional helper: get account by company + code (unique code within company)
        /// </summary>
        public async Task<Account?> GetByCodeAsync(int companyId, string code, CancellationToken ct = default)
        {
            const string sql = @"
SELECT AccountId, AccountGroupId, CompanyId, Code, Name, OpeningBalance, StartDate, EndDate, IsSystem
FROM Account
WHERE CompanyId = @CompanyId AND Code = @Code;
";
            using var conn = _dbFactory.CreateConnection();
            return await conn.QuerySingleOrDefaultAsync<Account>(sql, new { CompanyId = companyId, Code = code });
        }

        /// <summary>
        /// Create a new account and return the generated AccountId.
        /// </summary>
        public async Task<int> CreateAsync(Account account, CancellationToken ct = default)
        {
            const string sql = @"
INSERT INTO Account (AccountGroupId, CompanyId, Code, Name, OpeningBalance, StartDate, EndDate, IsSystem)
VALUES (@AccountGroupId, @CompanyId, @Code, @Name, @OpeningBalance, @StartDate, @EndDate, @IsSystem);
SELECT CAST(SCOPE_IDENTITY() AS int);
";
            using var conn = _dbFactory.CreateConnection();
            // If you want to pass cancellation token you'll need to use Task.Run or an updated Dapper with CT support.
            var id = await conn.ExecuteScalarAsync<int>(sql, new
            {
                account.AccountGroupId,
                account.CompanyId,
                account.Code,
                account.Name,
                account.OpeningBalance,
                account.StartDate,
                account.EndDate,
                account.IsSystem
            });
            return id;
        }

        /// <summary>
        /// Update an existing account (all writable fields).
        /// </summary>
        public async Task UpdateAsync(Account account, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE Account
SET AccountGroupId = @AccountGroupId,
    CompanyId = @CompanyId,
    Code = @Code,
    Name = @Name,
    OpeningBalance = @OpeningBalance,
    StartDate = @StartDate,
    EndDate = @EndDate,
    IsSystem = @IsSystem
WHERE AccountId = @AccountId;
";
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync(sql, new
            {
                account.AccountGroupId,
                account.CompanyId,
                account.Code,
                account.Name,
                account.OpeningBalance,
                account.StartDate,
                account.EndDate,
                account.IsSystem,
                account.AccountId
            });
        }

        /// <summary>
        /// Delete account (hard delete). If you use soft deletes, replace with UPDATE IsDeleted flag.
        /// </summary>
        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            const string sql = "DELETE FROM Account WHERE AccountId = @Id;";
            using var conn = _dbFactory.CreateConnection();
            await conn.ExecuteAsync(sql, new { Id = id });
        }


    }
}
