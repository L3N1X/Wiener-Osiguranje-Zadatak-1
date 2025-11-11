using WienerInsurance.Application.Models;
using WienerInsurance.Infrastructure.Database.Commands;

namespace WienerInsurance.Application.Services
{
    public class PartnerService(PartnerCommands partnerCommands) : IPartnerService
    {
        public PartnerCommands _partnerCommands = partnerCommands;

        public Task<int> CreatePartnerAsync(CreatePartnerModel createPartnerModel)
        {
            return _partnerCommands.CreatePartnerAsync(new Domain.Partner
            {
                FirstName = createPartnerModel.FirstName!,
                LastName = createPartnerModel.LastName!,
                Address = createPartnerModel.Address,
                ExternalCode = createPartnerModel.ExternalCode!,
                PartnerNumber = createPartnerModel.PartnerNumber!,
                CroatianPIN = createPartnerModel.CroatianPIN!,
                PartnerTypeId = createPartnerModel.PartnerTypeId!,
                CreateByUser = createPartnerModel.CreateByUser!,
                IsForeign = createPartnerModel.IsForeign!,
                Gender = createPartnerModel.Gender!
            });
        }
    }
}