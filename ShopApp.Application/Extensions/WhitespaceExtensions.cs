namespace ShopApp.Application.Extensions
{
    public static class WhitespaceExtensions
    {
        public static string CollapseWhitespace(this string? text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            char[] cleaned = text
                .Select(c => char.IsControl(c) ? ' ' : c)
                .ToArray();

            return string.Join(' ', new string(cleaned).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
