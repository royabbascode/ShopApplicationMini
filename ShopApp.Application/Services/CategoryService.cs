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

        public void Update(int id, string name)
        {
            string validName = GetValidName(name);
            Category category = FindById(id);

            category.Name = validName;
        }

        public void Delete(int id)
        {
            Category category = FindById(id);

            int productCount = _context.Products.Count(p => p.Category.Id == id);
            if (productCount > 0)
                throw new BusinessRuleException(string.Format(Messages.CategoryHasProducts, productCount));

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
                throw new ValidationException(Messages.SearchTextEmpty);

            string term = text.Trim();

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
            Category? category = _context.Categories.FirstOrDefault(c => c.Id == id);

            if (category is null)
                throw new NotFoundException(string.Format(Messages.CategoryNotFound, id));

            return category;
        }

        private static string GetValidName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException(Messages.CategoryNameEmpty);

            return name.Trim();
        }
    }
}
