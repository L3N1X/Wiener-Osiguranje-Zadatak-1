using System.ComponentModel.DataAnnotations;

namespace WienerInsurance.Application.Validation.Attributes
{
    public class ValidateCroatianPinAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            if(value == null)
                return new ValidationResult("Croatian PIN (OIB) is not valid");

            var oib = (string)value;

            if (string.IsNullOrWhiteSpace(oib) || oib.Length != 11 || oib.Any(c => c < '0' || c > '9'))
                return new ValidationResult("Croatian PIN (OIB) must contain exactly 11 digits");

            int checksum = 10;

            for (int i = 0; i < 10; i++)
            {
                checksum += oib[i] - '0';
                checksum %= 10;
                if (checksum == 0) checksum = 10;
                checksum *= 2;
                checksum %= 11;
            }

            int controlDigit = (11 - checksum) % 10;

            return controlDigit == (oib[10] - '0')
                ? ValidationResult.Success
                : new ValidationResult("Croatian PIN (OIB) is not valid");
        }
    }
}
