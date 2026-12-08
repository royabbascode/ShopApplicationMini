using ShopApp.Domain.Entities;

namespace ShopApp.Application.Interfaces
{
    public interface ICategoryService
    {
        void ValidateName(string name);
        Category Create(string name);
        void Update(int id, string? name);
        void Delete(int id, bool deleteProducts = false);
        Category GetById(int id);
        List<Category> SortByName();
        List<Category> SearchByName(string text);
        List<Category> GetAll();
    }
}
