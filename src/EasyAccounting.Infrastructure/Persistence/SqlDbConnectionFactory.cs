using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EasyAccounting.Infrastructure.Persistence
{
    public class SqlDbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _conn;

        public SqlDbConnectionFactory(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string DefaultConnection missing.");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_conn);
    }
}
