using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;

namespace ShopApp.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IAppDbContext _context;

        public ProductService(IAppDbContext context)
        {
            _context = context;
        }

        public Product Create(string name, int count, decimal price, int categoryId)
        {
            string validName = ValidateProductData(name, count, price);
            Category category = FindCategory(categoryId);

            var product = new Product
            {
                Name = validName,
                Count = count,
                Price = price,
                Category = category,
                CreatedDate = DateTime.Now
            };

            _context.AddProduct(product);
            return product;
        }

        public void Update(int id, string name, int count, decimal price, int categoryId)
        {
            string validName = ValidateProductData(name, count, price);
            Product product = FindById(id);
            Category category = FindCategory(categoryId);

            product.Name = validName;
            product.Count = count;
            product.Price = price;
            product.Category = category;
        }

        public void Delete(int id)
        {
            Product product = FindById(id);
            _context.RemoveProduct(product);
        }

        public Product GetById(int id)
        {
            return FindById(id);
        }

        public List<Product> SearchByName(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ValidationException(Messages.SearchTextEmpty);

            string term = text.Trim();

            List<Product> result = _context.Products
                .Where(p => p.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (result.Count == 0)
                throw new NotFoundException(Messages.NoProductSearchResults);

            return result;
        }

        public List<Product> FilterByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                throw new ValidationException(Messages.CategoryNameEmpty);

            string name = categoryName.Trim();

            List<Product> result = _context.Products
                .Where(p => string.Equals(p.Category.Name, name, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (result.Count == 0)
                throw new NotFoundException(string.Format(Messages.NoProductsInCategory, name));

            return result;
        }

        public List<Product> SortByPrice()
        {
            List<Product> sorted = _context.Products
                .OrderBy(p => p.Price)
                .ToList();

            if (sorted.Count == 0)
                throw new NotFoundException(Messages.NoProducts);

            return sorted;
        }

        public List<Product> GetAll()
        {
            if (_context.Products.Count == 0)
                throw new NotFoundException(Messages.NoProducts);

            return _context.Products.ToList();
        }

        private Product FindById(int id)
        {
            Product? product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product is null)
                throw new NotFoundException(string.Format(Messages.ProductNotFound, id));

            return product;
        }

        private Category FindCategory(int categoryId)
        {
            Category? category = _context.Categories.FirstOrDefault(c => c.Id == categoryId);

            if (category is null)
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, categoryId));

            return category;
        }

        private static string ValidateProductData(string? name, int count, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException(Messages.ProductNameEmpty);

            if (count < 0)
                throw new ValidationException(Messages.ProductCountNegative);

            if (price < 0)
                throw new ValidationException(Messages.ProductPriceNegative);

            return name.Trim();
        }
    }
}
