using WienerInsurance.Application.Models;

namespace WienerInsurance.Application.Services
{
    public interface IPolicyService
    {
        Task<int> CreatePolicyAsync(AddPolicyModel createPolicyModel);
    }
}
