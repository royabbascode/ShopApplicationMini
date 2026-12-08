using ShopApp.Application.Constants;
using ShopApp.Application.Exceptions;
using ShopApp.Application.Interfaces;
using ShopApp.ConsoleUI.Constants;
using ShopApp.ConsoleUI.Extensions;
using ShopApp.ConsoleUI.Helpers;
using ShopApp.Domain.Entities;

namespace ShopApp.ConsoleUI
{
    public class CategoryActions
    {
        private readonly ICategoryService _service;

        public CategoryActions(ICategoryService service)
        {
            _service = service;
        }

        public void Create()
        {
            string name = ConsoleInput.ReadValid(
                () => ConsoleInput.ReadString(UiMessages.PromptCategoryName),
                _service.ValidateName);

            Category category = _service.Create(name);

            ConsoleOutput.Success(Messages.CategoryCreated);
            ConsoleOutput.Info(category.ToDisplayString());
        }

        public void Update()
        {
            int id = ConsoleInput.ReadValid(
                () => ConsoleInput.ReadInt(UiMessages.PromptId),
                value => _service.GetById(value));

            Category current = _service.GetById(id);
            ConsoleOutput.Info(UiMessages.CurrentData);
            ConsoleOutput.Info(current.ToDisplayString());
            ConsoleOutput.Info(UiMessages.UpdateHint);

            string? name = ConsoleInput.ReadValidOptionalText(
                () => ConsoleInput.ReadOptionalString(UiMessages.UpdatePromptName),
                _service.ValidateName);

            if (name is null)
            {
                ConsoleOutput.Info(UiMessages.NothingChanged);
                return;
            }

            _service.Update(id, name);

            ConsoleOutput.Success(Messages.CategoryUpdated);
            ConsoleOutput.Info(UiMessages.UpdatedList);
            Print(_service.GetAll());
        }

        public void Delete()
        {
            ConsoleInput.RunWithRetry(() =>
            {
                int id = ConsoleInput.ReadInt(UiMessages.PromptId);

                try
                {
                    _service.Delete(id);
                    ConsoleOutput.Success(Messages.CategoryDeleted);
                }
                catch (CategoryHasProductsException ex)
                {
                    ConsoleOutput.Error(ex.Message);

                    string question = string.Format(UiMessages.ConfirmCascadeDelete, ex.ProductCount);
                    if (!ConsoleInput.Confirm(question))
                        throw new InputCancelledException();

                    _service.Delete(id, deleteProducts: true);
                    ConsoleOutput.Success(string.Format(Messages.CategoryAndProductsDeleted, ex.ProductCount));
                }
            });
        }

        public void GetById()
        {
            ConsoleInput.RunWithRetry(() =>
            {
                int id = ConsoleInput.ReadInt(UiMessages.PromptId);

                Category category = _service.GetById(id);

                ConsoleOutput.Info(category.ToDisplayString());
            });
        }

        public void SortByName()
        {
            Print(_service.SortByName());
        }

        public void SearchByName()
        {
            ConsoleInput.RunWithRetry(() =>
            {
                string text = ConsoleInput.ReadString(UiMessages.PromptSearchText);

                Print(_service.SearchByName(text));
            });
        }

        public void GetAll()
        {
            Print(_service.GetAll());
        }

        private static void Print(List<Category> categories)
        {
            foreach (Category category in categories)
                ConsoleOutput.Info(category.ToDisplayString());
        }
    }
}
