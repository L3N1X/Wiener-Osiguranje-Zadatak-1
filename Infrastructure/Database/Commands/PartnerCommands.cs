using Dapper;
using WienerInsurance.Domain;

namespace WienerInsurance.Infrastructure.Database.Commands
{
    public class PartnerCommands(IDbConnectionFactory dbConnectionFactory)
    {
        private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;
        public async Task<int> CreatePartnerAsync(Partner partner)
        {
            using var conn = _dbConnectionFactory.Create();
            var sql = @"
                INSERT INTO Partners
                    (FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId, CreateByUser, IsForeign, ExternalCode, Gender)
                VALUES
                    (@FirstName, @LastName, @Address, @PartnerNumber, @CroatianPIN, @PartnerTypeId, @CreateByUser, @IsForeign, @ExternalCode, @Gender);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";
            return await conn.ExecuteScalarAsync<int>(sql, partner);
        }
    }
}
