using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Extensions;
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

        public void EnsureCategoriesExist()
        {
            if (_context.Categories.Count == 0)
                throw new BusinessRuleException(Messages.CreateCategoryFirst);
        }

        public void ValidateName(string name)
        {
            GetValidName(name);
        }

        public void ValidateCount(int count)
        {
            if (count < 0)
                throw new ValidationException(Messages.ProductCountNegative);
        }

        public void ValidatePrice(decimal price)
        {
            if (price < 0)
                throw new ValidationException(Messages.ProductPriceNegative);

            if (decimal.Round(price, Limits.MaxPriceDecimals) != price)
                throw new ValidationException(string.Format(Messages.ProductPriceTooManyDecimals, Limits.MaxPriceDecimals));
        }

        public void ValidateCategoryId(int categoryId)
        {
            FindCategory(categoryId);
        }

        public Product Create(string name, int count, decimal price, int categoryId)
        {
            EnsureCategoriesExist();

            string validName = GetValidName(name);
            ValidateCount(count);
            ValidatePrice(price);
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

        public void Update(int id, string? name, int? count, decimal? price, int? categoryId)
        {
            Product product = FindById(id);

            string? validName = name is null ? null : GetValidName(name);

            if (count.HasValue)
                ValidateCount(count.Value);

            if (price.HasValue)
                ValidatePrice(price.Value);

            Category? category = categoryId.HasValue ? FindCategory(categoryId.Value) : null;

            if (validName is not null)
                product.Name = validName;

            if (count.HasValue)
                product.Count = count.Value;

            if (price.HasValue)
                product.Price = price.Value;

            if (category is not null)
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
                return GetAll();

            string term = text.CollapseWhitespace();

            List<Product> result = _context.Products
                .Where(p => p.Name.ContainsIgnoreCase(term))
                .ToList();

            if (result.Count == 0)
                throw new NotFoundException(Messages.NoProductSearchResults);

            return result;
        }

        public List<Product> FilterByCategoryName(string categoryName)
        {
            string name = categoryName.CollapseWhitespace();

            if (name.Length == 0)
                throw new ValidationException(Messages.CategoryNameEmpty);

            List<Product> result = _context.Products
                .Where(p => p.Category.Name.EqualsIgnoreCase(name))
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
            if (id < 0)
                throw new ValidationException(Messages.IdNegative);

            Product? product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product is null)
                throw new NotFoundException(string.Format(Messages.ProductNotFound, id));

            return product;
        }

        private Category FindCategory(int categoryId)
        {
            if (categoryId < 0)
                throw new ValidationException(Messages.IdNegative);

            Category? category = _context.Categories.FirstOrDefault(c => c.Id == categoryId);

            if (category is null)
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, categoryId));

            return category;
        }

        private static string GetValidName(string? name)
        {
            string normalized = name.CollapseWhitespace();

            if (normalized.Length == 0)
                throw new ValidationException(Messages.ProductNameEmpty);

            if (normalized.Length > Limits.MaxNameLength)
                throw new ValidationException(string.Format(Messages.ProductNameTooLong, Limits.MaxNameLength));

            return normalized;
        }
    }
}
