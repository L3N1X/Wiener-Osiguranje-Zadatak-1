using Microsoft.Data.SqlClient;
using System.Data;

namespace WienerInsurance.Infrastructure.Database
{
    public class SqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;
        public SqlConnectionFactory(string cs) => _connectionString = cs;
        public IDbConnection Create() => new SqlConnection(_connectionString);
    }
}
