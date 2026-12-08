using System.Globalization;
using ShopApp.ConsoleUI.Constants;
using ShopApp.Domain.Entities;

namespace ShopApp.ConsoleUI.Extensions
{
    public static class EntityExtensions
    {
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        public static string ToDisplayString(this Category category)
        {
            return $"{UiMessages.LabelId}: {category.Id} | " +
                   $"{UiMessages.LabelName}: {category.Name} | " +
                   $"{UiMessages.LabelCreatedDate}: {category.CreatedDate.ToString(DateFormat, CultureInfo.InvariantCulture)}";
        }

        public static string ToDisplayString(this Product product)
        {
            return $"{UiMessages.LabelId}: {product.Id} | " +
                   $"{UiMessages.LabelName}: {product.Name} | " +
                   $"{UiMessages.LabelCount}: {product.Count} | " +
                   $"{UiMessages.LabelPrice}: {product.Price.ToString("F2", CultureInfo.InvariantCulture)} | " +
                   $"{UiMessages.LabelCategory}: {product.Category.Name} | " +
                   $"{UiMessages.LabelCreatedDate}: {product.CreatedDate.ToString(DateFormat, CultureInfo.InvariantCulture)}";
        }
    }
}
