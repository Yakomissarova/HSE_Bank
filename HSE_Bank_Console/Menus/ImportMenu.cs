using Bank_Lib.Services.Interfaces;
using Bank_Lib.Commands;
using HSE_Bank_Console.Helpers;
using HSE_Bank_Console.MenuService;

namespace HSE_Bank_Console.Menus
{
    public class ImportMenu : MenuBase
    {
        private readonly IImportService _importService;
        private readonly IMenuService _menuService;
        private readonly CommandInvoker _invoker;

        public override string Title => "Импорт данных";

        public ImportMenu(IImportService importService, IMenuService menuService,  CommandInvoker invoker)
        {
            _importService = importService;
            _menuService = menuService;
            _invoker = invoker;

            Add("Импорт из CSV", () => ImportData("csv"));
            Add("Импорт из JSON", () => ImportData("json"));
            Add("Назад", () => _menuService.GoBack());
        }

        private void ImportData(string format)
        {
            Console.Clear();
            Console.WriteLine($"Импорт из формата: {format.ToUpper()}");
            Console.Write("Введите имя файла (например: data.csv): ");
            var fileName = Console.ReadLine();

            var importDir = PathHelper.GetExportDirectory();
            var filePath = Path.Combine(importDir, fileName ?? $"import.{format}");

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"\nФайл {filePath} не найден.");
                }
                else
                {
                    var cmd = new ImportDataCommand(_importService, format, filePath);
                    _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
                    Console.WriteLine($"\nДанные импортированы из {filePath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при импорте: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }


    }
}