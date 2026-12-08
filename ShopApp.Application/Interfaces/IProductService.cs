using ShopApp.Domain.Entities;

namespace ShopApp.Application.Interfaces
{
    public interface IProductService
    {
        void EnsureCategoriesExist();
        void ValidateName(string name);
        void ValidateCount(int count);
        void ValidatePrice(decimal price);
        void ValidateCategoryId(int categoryId);
        Product Create(string name, int count, decimal price, int categoryId);
        void Update(int id, string? name, int? count, decimal? price, int? categoryId);
        void Delete(int id);
        Product GetById(int id);
        List<Product> SearchByName(string text);
        List<Product> FilterByCategoryName(string categoryName);
        List<Product> SortByPrice();
        List<Product> GetAll();
    }
}
