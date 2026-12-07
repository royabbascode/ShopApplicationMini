using ShopApp.Application.Constants;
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
            string name = ConsoleInput.ReadString(UiMessages.PromptCategoryName);

            Category category = _service.Create(name);

            ConsoleOutput.Success(Messages.CategoryCreated);
            ConsoleOutput.Info(category.ToDisplayString());
        }

        public void Update()
        {
            int id = ConsoleInput.ReadInt(UiMessages.PromptId);
            string name = ConsoleInput.ReadString(UiMessages.PromptNewCategoryName);

            _service.Update(id, name);

            ConsoleOutput.Success(Messages.CategoryUpdated);
        }

        public void Delete()
        {
            int id = ConsoleInput.ReadInt(UiMessages.PromptId);

            _service.Delete(id);

            ConsoleOutput.Success(Messages.CategoryDeleted);
        }

        public void GetById()
        {
            int id = ConsoleInput.ReadInt(UiMessages.PromptId);

            Category category = _service.GetById(id);

            ConsoleOutput.Info(category.ToDisplayString());
        }

        public void SortByName()
        {
            Print(_service.SortByName());
        }

        public void SearchByName()
        {
            string text = ConsoleInput.ReadString(UiMessages.PromptSearchText);

            Print(_service.SearchByName(text));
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
