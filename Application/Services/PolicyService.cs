using WienerInsurance.Application.Models;
using WienerInsurance.Domain;
using WienerInsurance.Infrastructure.Database.Commands;

namespace WienerInsurance.Application.Services
{
    public class PolicyService(PolicyCommands policyCommands) : IPolicyService
    {
        private readonly PolicyCommands _policyCommands = policyCommands;

        public Task<int> CreatePolicyAsync(AddPolicyModel createPolicyModel)
        {
            return _policyCommands.CreatePolicyAsync(new Policy
            {
                PolicyNumber = createPolicyModel.PolicyNumber!,
                PolicyAmount = createPolicyModel.PolicyAmount,
                PartnerId = createPolicyModel.PartnerId
            });
        }
    }
}
