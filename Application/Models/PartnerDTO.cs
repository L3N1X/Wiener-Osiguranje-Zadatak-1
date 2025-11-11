namespace WienerInsurance.Application.Models
{
    public record PartnerDTO
    (int PartnerId, string FullName, string PartnerNumber, string CroatianPIN, int PartnerTypeId, DateTime CreatedAtUTC, bool IsForeign, string Gender, int TotalPolicyCount, decimal TotalPolicyAmount);
}
