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
            
            // Strategy
            services.AddScoped<IDataParseStrategy, CsvParseStrategy>(); // по умолчанию
            services.AddScoped<CsvParseStrategy>();
            services.AddScoped<JsonParseStrategy>();
            
            // Visitors
            services.AddScoped<IDataVisitor, CsvExportVisitor>();
            services.AddScoped<IDataVisitor, JsonExportVisitor>();
            services.AddScoped<IDataVisitor, TxtExportVisitor>();
            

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
            
            var operationService = provider.GetRequiredService<IOperationService>();
            if (operationService is IObservable observable)
            {
                var observers = provider.GetServices<IObserver>();
                foreach (var obs in observers)
                    observable.Attach(obs);
            }

            var menuService = provider.GetRequiredService<IMenuService>();
            var mainMenu = provider.GetRequiredService<MainMenu>();
            menuService.Show(mainMenu);
        }
    }
}
