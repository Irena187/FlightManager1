using System;
using System.ComponentModel.DataAnnotations;

namespace FlightManager.Validation
{
    /// <summary>
    /// Validates a Bulgarian EGN (ЕГН) — 10-digit national identifier.
    /// Rules:
    ///   1. Exactly 10 digits.
    ///   2. First 6 digits encode a valid birth date (YYMMDD).
    ///      Months 01–12 → born 1900–1999
    ///      Months 21–32 → born 1800–1899
    ///      Months 41–52 → born 2000–2099
    ///   3. Checksum: weights [2,4,8,5,10,9,7,3,6,1], sum mod 11, if ≥10 → 0.
    /// </summary>
    public class BulgarianEgnAttribute : ValidationAttribute
    {
        private static readonly int[] Weights = { 2, 4, 8, 5, 10, 9, 7, 3, 6, 1 };

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return new ValidationResult("National ID (EGN) is required.");

            string egn = value.ToString().Trim();

            if (egn.Length != 10 || !System.Text.RegularExpressions.Regex.IsMatch(egn, @"^\d{10}$"))
                return new ValidationResult(ErrorMessage ?? "EGN must be exactly 10 digits.");

            int[] digits = new int[10];
            for (int i = 0; i < 10; i++)
                digits[i] = egn[i] - '0';

            int year = digits[0] * 10 + digits[1];
            int month = digits[2] * 10 + digits[3];
            int day = digits[4] * 10 + digits[5];

            if (month >= 41 && month <= 52)
            {
                month -= 40;
                year += 2000;
            }
            else if (month >= 21 && month <= 32)
            {
                month -= 20;
                year += 1800;
            }
            else if (month >= 1 && month <= 12)
            {
                year += 1900;
            }
            else
            {
                return new ValidationResult(ErrorMessage ?? "EGN contains an invalid birth month.");
            }

            if (!IsValidDate(year, month, day))
                return new ValidationResult(ErrorMessage ?? "EGN contains an invalid birth date.");

            int sum = 0;
            for (int i = 0; i < 9; i++)
                sum += digits[i] * Weights[i];

            int remainder = sum % 11;
            int expectedChecksum = remainder < 10 ? remainder : 0;

            if (digits[9] != expectedChecksum)
                return new ValidationResult(ErrorMessage ?? "EGN checksum is invalid.");

            return ValidationResult.Success;
        }

        private static bool IsValidDate(int year, int month, int day)
        {
            if (month < 1 || month > 12 || day < 1) return false;
            try
            {
                var date = new DateTime(year, month, day);
                return date <= DateTime.Today;
            }
            catch
            {
                return false;
            }
        }
    }
}