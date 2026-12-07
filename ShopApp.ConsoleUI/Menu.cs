using ShopApp.Application.Exceptions;
using ShopApp.Application.Interfaces;
using ShopApp.ConsoleUI.Constants;
using ShopApp.ConsoleUI.Helpers;

namespace ShopApp.ConsoleUI
{
    public class Menu
    {
        private const int ExitChoice = 0;
        private const int MaxChoice = 15;

        private readonly Dictionary<int, Action> _actions;

        public Menu(ICategoryService categoryService, IProductService productService)
        {
            var categories = new CategoryActions(categoryService);
            var products = new ProductActions(productService);

            _actions = new Dictionary<int, Action>
            {
                [1] = categories.Create,
                [2] = categories.Update,
                [3] = categories.Delete,
                [4] = categories.GetById,
                [5] = categories.SortByName,
                [6] = categories.SearchByName,
                [7] = categories.GetAll,
                [8] = products.Create,
                [9] = products.Update,
                [10] = products.Delete,
                [11] = products.GetById,
                [12] = products.SearchByName,
                [13] = products.FilterByCategoryName,
                [14] = products.SortByPrice,
                [15] = products.GetAll
            };
        }

        public void Run()
        {
            try
            {
                while (true)
                {
                    PrintMenu();
                    int choice = ReadChoice();

                    if (choice == ExitChoice)
                    {
                        ConsoleOutput.Info(UiMessages.Goodbye);
                        return;
                    }

                    Console.WriteLine();
                    Execute(_actions[choice]);

                    Console.WriteLine();
                    ConsoleInput.ReadString(UiMessages.PromptContinue);
                }
            }
            catch (InputEndedException)
            {
                Console.WriteLine();
                ConsoleOutput.Info(UiMessages.InputEnded);
            }
        }

        private static void Execute(Action action)
        {
            try
            {
                action();
            }
            catch (NotFoundException ex)
            {
                ConsoleOutput.Error(ex.Message);
            }
            catch (ValidationException ex)
            {
                ConsoleOutput.Error(ex.Message);
            }
            catch (BusinessRuleException ex)
            {
                ConsoleOutput.Error(ex.Message);
            }
            catch (InputEndedException)
            {
                throw;
            }
            catch (Exception)
            {
                ConsoleOutput.Error(UiMessages.UnexpectedError);
            }
        }

        private static int ReadChoice()
        {
            while (true)
            {
                string input = ConsoleInput.ReadString(UiMessages.MenuChoicePrompt);

                if (int.TryParse(input, out int choice) && choice >= ExitChoice && choice <= MaxChoice)
                    return choice;

                ConsoleOutput.Error(UiMessages.InvalidMenuChoice);
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine();
            ConsoleOutput.Info(UiMessages.MenuTitle);
            ConsoleOutput.Info(UiMessages.MenuCategoriesHeader);
            ConsoleOutput.Info(UiMessages.MenuCreateCategory);
            ConsoleOutput.Info(UiMessages.MenuUpdateCategory);
            ConsoleOutput.Info(UiMessages.MenuDeleteCategory);
            ConsoleOutput.Info(UiMessages.MenuGetCategoryById);
            ConsoleOutput.Info(UiMessages.MenuSortCategories);
            ConsoleOutput.Info(UiMessages.MenuSearchCategories);
            ConsoleOutput.Info(UiMessages.MenuGetAllCategories);
            ConsoleOutput.Info(UiMessages.MenuProductsHeader);
            ConsoleOutput.Info(UiMessages.MenuCreateProduct);
            ConsoleOutput.Info(UiMessages.MenuUpdateProduct);
            ConsoleOutput.Info(UiMessages.MenuDeleteProduct);
            ConsoleOutput.Info(UiMessages.MenuGetProductById);
            ConsoleOutput.Info(UiMessages.MenuSearchProducts);
            ConsoleOutput.Info(UiMessages.MenuFilterProducts);
            ConsoleOutput.Info(UiMessages.MenuSortProducts);
            ConsoleOutput.Info(UiMessages.MenuGetAllProducts);
            ConsoleOutput.Info(UiMessages.MenuExit);
        }
    }
}
