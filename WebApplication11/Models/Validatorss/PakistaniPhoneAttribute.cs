using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace WebApplication11.Models.Validators
{
    /// <summary>
    /// Custom validation attribute to ensure phone number follows Pakistani mobile format
    /// Must start with 03 and be exactly 11 digits
    /// </summary>
    public class PakistaniPhoneAttribute : ValidationAttribute
    {
        public PakistaniPhoneAttribute()
        {
            ErrorMessage = "Phone number must start with 03 and be exactly 11 digits (e.g., 03001234567)";
        }

        public override bool IsValid(object? value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return false;
            }

            string phone = value.ToString()!.Trim();

            // Must be exactly 11 digits, starting with 03
            return Regex.IsMatch(phone, @"^03\d{9}$");
        }
    }
}
