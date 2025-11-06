using Microsoft.Extensions.DependencyInjection;
using Bank_Lib.Data;
using Bank_Lib.Facades;
using Bank_Lib.Services;
using Bank_Lib.Services.Interfaces;
using Bank_Lib.Commands;
using HSE_Bank_Console.Menus;
using HSE_Bank_Console.MenuService;
using Bank_Lib.Factories;
using Bank_Lib.Import;
using Bank_Lib.Import.Strategies;
using Bank_Lib.Observers;
using System.Globalization;
using Bank_Lib.Export;

namespace HSE_Bank_Console
{
    class Program
    {
        static void Main()
        {
            CultureInfo culture = new CultureInfo("ru-RU");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            var services = new ServiceCollection();

            // Repositories
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IOperationRepository, OperationRepository>();

            // Services
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IOperationService, OperationService>();
            services.AddScoped<IExportService, ExportService>();
            services.AddScoped<IImportService, ImportService>();

            // Factory
            services.AddScoped<IServiceFactory, ServiceFactory>();

            // Facades
            services.AddScoped<AccountFacade>();
            services.AddScoped<CategoryFacade>();
            services.AddScoped<OperationFacade>();

            // Import Strategies
            services.AddScoped<CsvParseStrategy>();
            services.AddScoped<JsonParseStrategy>();

            // Export Visitors
            services.AddScoped<CsvExportVisitor>();
            services.AddScoped<JsonExportVisitor>();
            services.AddScoped<TxtExportVisitor>();

            // CommandInvoker
            services.AddSingleton<CommandInvoker>();

            // Menus
            services.AddSingleton<IMenuService, ConsoleMenuService>();
            services.AddSingleton<AccountMenu>();
            services.AddSingleton<CategoryMenu>();
            services.AddSingleton<OperationMenu>();
            services.AddSingleton<CommandHistoryMenu>();
            services.AddSingleton<ImportMenu>();
            services.AddSingleton<ExportMenu>();
            services.AddSingleton<MainMenu>();

            // Observers
            services.AddSingleton<IObserver, FileLoggerObserver>();
            services.AddSingleton<IObserver, ConsoleNotificationObserver>();

            var provider = services.BuildServiceProvider();

            // Подключаем наблюдателей к OperationService
            var operationService = provider.GetRequiredService<IOperationService>();
            if (operationService is IObservable observable)
            {
                foreach (var obs in provider.GetServices<IObserver>())
                    observable.Attach(obs);
            }

            // Запуск главного меню
            var menuService = provider.GetRequiredService<IMenuService>();
            var mainMenu = provider.GetRequiredService<MainMenu>();
            menuService.Show(mainMenu);
        }
    }
}
