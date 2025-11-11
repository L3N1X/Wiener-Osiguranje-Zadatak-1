using WienerInsurance.Application.Models;

namespace WienerInsurance.Application.Services
{
    public interface IPartnerService
    {
        Task<int> CreatePartnerAsync(CreatePartnerModel createPartnerModel);
    }
}
