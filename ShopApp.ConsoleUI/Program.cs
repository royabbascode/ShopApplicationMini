using System.Text;
using ShopApp.Application.Services;
using ShopApp.ConsoleUI;
using ShopApp.Infrastructure.Data;

var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
Console.OutputEncoding = utf8;
Console.InputEncoding = utf8;

var dbContext = new AppDbContext();
var categoryService = new CategoryService(dbContext);
var productService = new ProductService(dbContext);

new Menu(categoryService, productService).Run();
