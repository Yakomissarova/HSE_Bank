using Microsoft.Extensions.DependencyInjection;
using Bank_Lib.Data;
using Bank_Lib.Facades;
using Bank_Lib.Services;
using Bank_Lib.Services.Interfaces;
using Bank_Lib.Commands;
using HSE_Bank_Console.Menus;
using HSE_Bank_Console.MenuService;

namespace HSE_Bank_Console
{
    class Program
    {
        static void Main()
        {
            var services = new ServiceCollection();

            // Data repositories (scoped)
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IOperationRepository, OperationRepository>();

            // Services
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IOperationService, OperationService>();
            services.AddScoped<IAnalyticsService, AnalyticsService>();

            // Facades
            services.AddScoped<AccountFacade>();
            services.AddScoped<CategoryFacade>();
            services.AddScoped<OperationFacade>();

            // CommandInvoker is shared
            services.AddSingleton<CommandInvoker>();

            // Menu system
            services.AddSingleton<IMenuService, ConsoleMenuService>();
            services.AddSingleton<AccountMenu>();
            services.AddSingleton<CategoryMenu>();
            services.AddSingleton<OperationMenu>();
            services.AddSingleton<CommandHistoryMenu>();
            // MainMenu needs facades directly for business scenario, so inject AccountFacade, OperationFacade, CategoryFacade
            services.AddSingleton<MainMenu>();

            var provider = services.BuildServiceProvider();

            // start main menu
            var menuService = provider.GetRequiredService<IMenuService>();
            var main = provider.GetRequiredService<MainMenu>();
            menuService.Show(main);
        }
    }
}