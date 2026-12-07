namespace ShopApp.Application.Extensions
{
    public static class TextComparisonExtensions
    {
        public static bool ContainsIgnoreCase(this string source, string value)
        {
            return Normalize(source).Contains(Normalize(value), StringComparison.Ordinal);
        }

        public static bool EqualsIgnoreCase(this string source, string value)
        {
            return string.Equals(Normalize(source), Normalize(value), StringComparison.Ordinal);
        }

        private static string Normalize(string text)
        {
            return text
                .Replace('İ', 'i')
                .Replace('I', 'i')
                .Replace('ı', 'i')
                .ToLowerInvariant();
        }
    }
}
