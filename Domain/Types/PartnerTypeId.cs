using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WienerInsurance.Domain.Types
{
    public static class PartnerTypeId
    {
        public const int Personal = 1;
        public const int Legal = 2;
        public static string ToString(int partnerTypeId) => partnerTypeId switch
        {
            Personal => "Personal",
            Legal => "Legal",
            _ => throw new ArgumentException("Invalid PartnerTypeId", nameof(partnerTypeId))
        };
    }
}
