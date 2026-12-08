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
        private readonly ICategoryService _categoryService;

        public ProductActions(IProductService service, ICategoryService categoryService)
        {
            _service = service;
            _categoryService = categoryService;
        }

        public void Create()
        {
            _service.EnsureCategoriesExist();
            PrintAvailableCategories();

            string name = ConsoleInput.ReadValid(
                () => ConsoleInput.ReadString(UiMessages.PromptProductName),
                _service.ValidateName);

            int count = ConsoleInput.ReadValid(
                () => ConsoleInput.ReadInt(UiMessages.PromptProductCount),
                _service.ValidateCount);

            decimal price = ConsoleInput.ReadValid(
                () => ConsoleInput.ReadDecimal(UiMessages.PromptProductPrice),
                _service.ValidatePrice);

            int categoryId = ConsoleInput.ReadValid(
                () => ConsoleInput.ReadInt(UiMessages.PromptCategoryId),
                _service.ValidateCategoryId);

            Product product = _service.Create(name, count, price, categoryId);

            ConsoleOutput.Success(Messages.ProductCreated);
            ConsoleOutput.Info(product.ToDisplayString());
        }

        public void Update()
        {
            int id = ConsoleInput.ReadValid(
                () => ConsoleInput.ReadInt(UiMessages.PromptId),
                value => _service.GetById(value));

            Product current = _service.GetById(id);
            ConsoleOutput.Info(UiMessages.CurrentData);
            ConsoleOutput.Info(current.ToDisplayString());
            ConsoleOutput.Info(UiMessages.UpdateHint);

            string? name = ConsoleInput.ReadValidOptionalText(
                () => ConsoleInput.ReadOptionalString(UiMessages.UpdatePromptName),
                _service.ValidateName);

            int? count = ConsoleInput.ReadValidOptional(
                () => ConsoleInput.ReadOptionalInt(UiMessages.UpdatePromptCount),
                _service.ValidateCount);

            decimal? price = ConsoleInput.ReadValidOptional(
                () => ConsoleInput.ReadOptionalDecimal(UiMessages.UpdatePromptPrice),
                _service.ValidatePrice);

            PrintAvailableCategories();
            int? categoryId = ConsoleInput.ReadValidOptional(
                () => ConsoleInput.ReadOptionalInt(UiMessages.UpdatePromptCategoryId),
                _service.ValidateCategoryId);

            if (name is null && count is null && price is null && categoryId is null)
            {
                ConsoleOutput.Info(UiMessages.NothingChanged);
                return;
            }

            _service.Update(id, name, count, price, categoryId);

            ConsoleOutput.Success(Messages.ProductUpdated);
            ConsoleOutput.Info(UiMessages.UpdatedList);
            Print(_service.GetAll());
        }

        public void Delete()
        {
            ConsoleInput.RunWithRetry(() =>
            {
                int id = ConsoleInput.ReadInt(UiMessages.PromptId);

                _service.Delete(id);

                ConsoleOutput.Success(Messages.ProductDeleted);
            });
        }

        public void GetById()
        {
            ConsoleInput.RunWithRetry(() =>
            {
                int id = ConsoleInput.ReadInt(UiMessages.PromptId);

                Product product = _service.GetById(id);

                ConsoleOutput.Info(product.ToDisplayString());
            });
        }

        public void SearchByName()
        {
            ConsoleInput.RunWithRetry(() =>
            {
                string text = ConsoleInput.ReadString(UiMessages.PromptSearchText);

                Print(_service.SearchByName(text));
            });
        }

        public void FilterByCategoryName()
        {
            ConsoleInput.RunWithRetry(() =>
            {
                string categoryName = ConsoleInput.ReadString(UiMessages.PromptCategoryNameFilter);

                Print(_service.FilterByCategoryName(categoryName));
            });
        }

        public void SortByPrice()
        {
            Print(_service.SortByPrice());
        }

        public void GetAll()
        {
            Print(_service.GetAll());
        }

        private void PrintAvailableCategories()
        {
            ConsoleOutput.Info(UiMessages.AvailableCategories);

            foreach (Category category in _categoryService.GetAll())
                ConsoleOutput.Info(category.ToDisplayString());
        }

        private static void Print(List<Product> products)
        {
            foreach (Product product in products)
                ConsoleOutput.Info(product.ToDisplayString());
        }
    }
}
