using System.ComponentModel.DataAnnotations;
using WienerInsurance.Application.Validation.Attributes;

namespace WienerInsurance.Application.Models
{
    public class CreatePartnerModel
    {
        [Required(ErrorMessage = "First name is required")]
        [MaxLength(255, ErrorMessage = "First name can be max 255 characters")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [MaxLength(255, ErrorMessage = "Last name can be max 255 characters")]
        public string? LastName { get; set; }

        [MaxLength(512, ErrorMessage = "Last name can be max 255 characters")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Partner number is required")]
        [RegularExpression("^[0-9]{20}$", ErrorMessage = "Partner number must contain exactly 20 digits")]
        public string? PartnerNumber { get; set; }

        [Required(ErrorMessage = "External code is required")]
        [RegularExpression("^[0-9]{10,20}$", ErrorMessage = "External code must contain 10 to 20 digits")]
        public string? ExternalCode { get; set; }

        [Required(ErrorMessage = "Croatian PIN (OIB) is required")]
        [ValidateCroatianPin]
        public string? CroatianPIN { get; set; }

        [Required(ErrorMessage = "Partner type is required")]
        public int PartnerTypeId { get; set; } = Domain.Types.PartnerTypeId.Personal;   
        public string? CreateByUser { get; set; }

        [Required]
        public bool IsForeign { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string? Gender { get; set; }
    }
}
