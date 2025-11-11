using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WienerInsurance.Domain
{
    public class Policy
    {
        public int PolicyId { get; init; }
        public required int PartnerId { get; set; }
        public required string PolicyNumber { get; set; }
        public required decimal PolicyAmount { get; set; }   
    }
}
