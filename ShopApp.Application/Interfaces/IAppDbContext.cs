using ShopApp.Domain.Entities;

namespace ShopApp.Application.Interfaces
{
    public interface IAppDbContext
    {
        List<Category> Categories { get; }
        List<Product> Products { get; }

        void AddCategory(Category category);
        void AddProduct(Product product);
        bool RemoveCategory(Category category);
        bool RemoveProduct(Product product);
    }
}
