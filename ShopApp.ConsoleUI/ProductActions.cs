using ShopApp.Application.Constants;
using ShopApp.Application.Interfaces;
using ShopApp.ConsoleUI.Constants;
using ShopApp.ConsoleUI.Extensions;
using ShopApp.ConsoleUI.Helpers;
using ShopApp.Domain.Entities;

namespace ShopApp.ConsoleUI
{
    public class ProductActions
    {
        private readonly IProductService _service;

        public ProductActions(IProductService service)
        {
            _service = service;
        }

        public void Create()
        {
            string name = ConsoleInput.ReadString(UiMessages.PromptProductName);
            int count = ConsoleInput.ReadInt(UiMessages.PromptProductCount);
            decimal price = ConsoleInput.ReadDecimal(UiMessages.PromptProductPrice);
            int categoryId = ConsoleInput.ReadInt(UiMessages.PromptCategoryId);

            Product product = _service.Create(name, count, price, categoryId);

            ConsoleOutput.Success(Messages.ProductCreated);
            ConsoleOutput.Info(product.ToDisplayString());
        }

        public void Update()
        {
            int id = ConsoleInput.ReadInt(UiMessages.PromptId);
            string name = ConsoleInput.ReadString(UiMessages.PromptProductName);
            int count = ConsoleInput.ReadInt(UiMessages.PromptProductCount);
            decimal price = ConsoleInput.ReadDecimal(UiMessages.PromptProductPrice);
            int categoryId = ConsoleInput.ReadInt(UiMessages.PromptCategoryId);

            _service.Update(id, name, count, price, categoryId);

            ConsoleOutput.Success(Messages.ProductUpdated);
        }

        public void Delete()
        {
            int id = ConsoleInput.ReadInt(UiMessages.PromptId);

            _service.Delete(id);

            ConsoleOutput.Success(Messages.ProductDeleted);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadInt(UiMessages.PromptId);

            Product product = _service.GetById(id);

            ConsoleOutput.Info(product.ToDisplayString());
        }

        public void SearchByName()
        {
            string text = ConsoleInput.ReadString(UiMessages.PromptSearchText);

            Print(_service.SearchByName(text));
        }

        public void FilterByCategoryName()
        {
            string categoryName = ConsoleInput.ReadString(UiMessages.PromptCategoryNameFilter);

            Print(_service.FilterByCategoryName(categoryName));
        }

        public void SortByPrice()
        {
            Print(_service.SortByPrice());
        }

        public void GetAll()
        {
            Print(_service.GetAll());
        }

        private static void Print(List<Product> products)
        {
            foreach (Product product in products)
                ConsoleOutput.Info(product.ToDisplayString());
        }
    }
}
