using System.ComponentModel.DataAnnotations;

namespace WienerInsurance.Application.Models
{
    public class AddPolicyModel
    {
        [Required(ErrorMessage = "Partner is required")]
        public int PartnerId { get; set; }

        [Required(ErrorMessage = "Policy number is required")]
        [RegularExpression("^[0-9]{10,15}$", ErrorMessage = "Policy number must consist of 10 - 15 digits")]
        public string? PolicyNumber { get; set; }

        [Required(ErrorMessage = "Policy amount is required")]
        public decimal PolicyAmount { get; set; }
    }
}
