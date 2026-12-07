using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;

namespace ShopApp.Infrastructure.Data
{
    public class AppDbContext : IAppDbContext
    {
        private int _categoryIdCounter;
        private int _productIdCounter;

        public List<Category> Categories { get; } = new();
        public List<Product> Products { get; } = new();

        public void AddCategory(Category category)
        {
            category.Id = ++_categoryIdCounter;
            Categories.Add(category);
        }

        public void AddProduct(Product product)
        {
            product.Id = ++_productIdCounter;
            Products.Add(product);
        }

        public bool RemoveCategory(Category category) => Categories.Remove(category);

        public bool RemoveProduct(Product product) => Products.Remove(product);
    }
}
