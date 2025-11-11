namespace WienerInsurance.Application.Models
{
    public record PartnerDetailsDTO
    (int PartnerId, string FullName, string? Address, string PartnerNumber, string CroatianPIN, int PartnerTypeId, DateTime CreatedAtUTC, string CreateByUser, string ExternalCode, bool IsForeign, string Gender, int TotalPolicyCount, decimal TotalPolicyAmount);
}
