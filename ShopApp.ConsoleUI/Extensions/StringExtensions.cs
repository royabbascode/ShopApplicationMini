using System.Globalization;

namespace ShopApp.ConsoleUI.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Parses a decimal that may use either '.' or ',' as the decimal separator.
        /// Negative values are parsed successfully; rejecting them is the service's job.
        /// </summary>
        public static bool TryParseDecimalFlexible(this string? input, out decimal result)
        {
            result = 0;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            string normalized = input.Trim().Replace(',', '.');

            return decimal.TryParse(
                normalized,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out result);
        }
    }
}
