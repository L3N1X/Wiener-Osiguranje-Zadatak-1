using Dapper;
using WienerInsurance.Application.Models;
using WienerInsurance.Domain;

namespace WienerInsurance.Infrastructure.Database.Queries
{
    public class PartnerQueries(IDbConnectionFactory dbConnectionFactory)
    {
        private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;
        public async Task<IEnumerable<PartnerDTO>> GetPartnersAsync()
        {
            using var conn = _dbConnectionFactory.Create();
            const string sql = @"
                SELECT 
                    PartnerId,
                    FirstName + ' ' + LastName AS FullName, 
                    PartnerNumber,
                    CroatianPIN, 
                    PartnerTypeId, 
                    CreatedAtUTC,
                    IsForeign, 
                    Gender, 
                    (SELECT COUNT(*) FROM Policies WHERE PartnerId = p.PartnerId) AS TotalPolicyCount,
                    (SELECT ISNULL(SUM(PolicyAmount), 0) FROM Policies WHERE PartnerId = p.PartnerId) AS TotalPolicyAmount
                FROM Partners p ORDER BY CreatedAtUTC DESC
            ";
            return await conn.QueryAsync<PartnerDTO>(sql);
        }

        public async Task<PartnerDetailsDTO> GetPartnerDetailsAsync(int partnerId)
        {
            using var conn = _dbConnectionFactory.Create();
            const string sql = @"
                SELECT 
                    PartnerId,
                    FirstName + ' ' + LastName AS FullName, 
					Address,
                    PartnerNumber,
                    CroatianPIN, 
                    PartnerTypeId, 
                    CreatedAtUTC,
					CreateByUser,
					ExternalCode,
                    IsForeign, 
                    Gender, 
                    (SELECT COUNT(*) FROM Policies WHERE PartnerId = p.PartnerId) AS TotalPolicyCount,
                    (SELECT ISNULL(SUM(PolicyAmount), 0) FROM Policies WHERE PartnerId = p.PartnerId) AS TotalPolicyAmount
                FROM Partners p
				where PartnerId = @PartnerId
            ";
            return await conn.QuerySingleOrDefaultAsync<PartnerDetailsDTO>(sql, new { PartnerId = partnerId }) ?? throw new ArgumentException($"Partner with PartnerId: {partnerId} was not found");
        }
    }
}
