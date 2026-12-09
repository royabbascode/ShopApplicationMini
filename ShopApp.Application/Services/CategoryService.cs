using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Extensions;
using ShopApp.Application.Interfaces;
using ShopApp.Domain.Entities;

namespace ShopApp.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IAppDbContext _context;

        public CategoryService(IAppDbContext context)
        {
            _context = context;
        }

        public void ValidateName(string name)
        {
            GetValidName(name);
        }

        public Category Create(string name)
        {
            string validName = GetValidName(name);

            var category = new Category
            {
                Name = validName,
                CreatedDate = DateTime.Now
            };

            _context.AddCategory(category);
            return category;
        }

        public void Update(int id, string? name)
        {
            Category category = FindById(id);

            if (name is null)
                return;

            category.Name = GetValidName(name);
        }

        public void Delete(int id, bool deleteProducts = false)
        {
            Category category = FindById(id);

            List<Product> products = _context.Products
                .Where(p => p.Category.Id == id)
                .ToList();

            if (products.Count > 0)
            {
                if (!deleteProducts)
                    throw new CategoryHasProductsException(products.Count);

                foreach (Product product in products)
                    _context.RemoveProduct(product);
            }

            _context.RemoveCategory(category);
        }

        public Category GetById(int id)
        {
            return FindById(id);
        }

        public List<Category> SortByName()
        {
            List<Category> sorted = _context.Categories
                .OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            if (sorted.Count == 0)
                throw new NotFoundException(Messages.NoCategories);

            return sorted;
        }

        public List<Category> SearchByName(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return GetAll();

            string term = text.CollapseWhitespace();

            List<Category> result = _context.Categories
                .Where(c => c.Name.ContainsIgnoreCase(term))
                .ToList();

            if (result.Count == 0)
                throw new NotFoundException(Messages.NoCategorySearchResults);

            return result;
        }

        public List<Category> GetAll()
        {
            if (_context.Categories.Count == 0)
                throw new NotFoundException(Messages.NoCategories);

            return _context.Categories.ToList();
        }

        private Category FindById(int id)
        {
            if (id < 0)
                throw new ValidationException(Messages.IdNegative);

            Category? category = _context.Categories.FirstOrDefault(c => c.Id == id);

            if (category is null)
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, id));

            return category;
        }

        private static string GetValidName(string? name)
        {
            string normalized = name.CollapseWhitespace();

            if (normalized.Length == 0)
                throw new ValidationException(Messages.CategoryNameEmpty);

            if (normalized.Length > Limits.MaxNameLength)
                throw new ValidationException(string.Format(Messages.CategoryNameTooLong, Limits.MaxNameLength));

            if (normalized.Any(char.IsDigit))
                throw new ValidationException(Messages.CategoryNameContainsDigit);

            return normalized;
        }
    }
}
