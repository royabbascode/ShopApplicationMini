using System.Text;
using ShopApp.Application.Services;
using ShopApp.ConsoleUI;
using ShopApp.ConsoleUI.Constants;
using ShopApp.ConsoleUI.Helpers;
using ShopApp.Infrastructure.Data;

var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
Console.OutputEncoding = utf8;
Console.InputEncoding = utf8;

var dbContext = new AppDbContext();
var categoryService = new CategoryService(dbContext);
var productService = new ProductService(dbContext);

try
{
    new Menu(categoryService, productService).Run();
}
catch (Exception)
{
    ConsoleOutput.Error(UiMessages.UnexpectedError);
}
