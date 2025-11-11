using Dapper;
using WienerInsurance.Domain;

namespace WienerInsurance.Infrastructure.Database.Commands
{
    public class PolicyCommands(IDbConnectionFactory dbConnectionFactory)
    {
        private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;
        public async Task<int> CreatePolicyAsync(Policy policy)
        {
            using var conn = _dbConnectionFactory.Create();
            var sql = @"
                INSERT INTO Policies (PolicyNumber, PolicyAmount, PartnerId) values (@PolicyNumber, @PolicyAmount, @PartnerId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";
            return await conn.ExecuteScalarAsync<int>(sql, policy);
        }
    }
}
