using System.Globalization;

namespace ShopApp.ConsoleUI.Extensions
{
    public static class StringExtensions
    {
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
