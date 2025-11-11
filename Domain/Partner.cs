using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WienerInsurance.Domain
{
    public class Partner 
    {
        public int PartnerId { get; init; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? Address { get; set; }
        public string ExternalCode { get; set; }
        public required string PartnerNumber { get; set; }
        public required string CroatianPIN { get; set; }
        public required int PartnerTypeId { get; set; }
        public DateTime CreatedAtUTC { get; init; }
        public required string CreateByUser { get; set; }
        public bool IsForeign { get; set; }

        public required string Gender { get; set; }
    }
}
