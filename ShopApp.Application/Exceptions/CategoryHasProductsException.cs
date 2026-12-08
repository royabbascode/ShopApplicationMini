using ShopApp.Application.Constants;

namespace ShopApp.Application.Exceptions
{
    public class CategoryHasProductsException : BusinessRuleException
    {
        public int ProductCount { get; }

        public CategoryHasProductsException(int productCount)
            : base(string.Format(Messages.CategoryHasProducts, productCount))
        {
            ProductCount = productCount;
        }
    }
}
