using Bank_Lib.Services.Interfaces;
using Bank_Lib.Commands;
using HSE_Bank_Console.MenuService;
using HSE_Bank_Console.Helpers;

namespace HSE_Bank_Console.Menus
{
    public class ExportMenu : MenuBase
    {
        private readonly IExportService _exportService;
        private readonly IMenuService _menuService;
        private readonly CommandInvoker _invoker;


        public override string Title => "Экспорт данных";

        public ExportMenu(IExportService exportService, IMenuService menuService, CommandInvoker invoker)
        {
            _exportService = exportService;
            _menuService = menuService;
            _invoker = invoker;

            Add("Экспорт в CSV", () => ExportData("csv"));
            Add("Экспорт в JSON", () => ExportData("json"));
            Add("Экспорт в TXT", () => ExportData("txt"));
            Add("Назад", () => _menuService.GoBack());
        }

        private void ExportData(string format)
        {
            Console.Clear();
            Console.WriteLine($"Экспорт в формат: {format.ToUpper()}");
            Console.Write("Введите имя файла (например: data.csv): ");
            var fileName = Console.ReadLine();

            var exportDir = PathHelper.GetExportDirectory();
            var filePath = Path.Combine(exportDir, fileName ?? $"export.{format}");

            try
            {
                if (!File.Exists(filePath))
                {
                    using (File.Create(filePath)) { }
                }

                var cmd = new ExportDataCommand(_exportService, format, filePath);
                _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));

                Console.WriteLine($"\nФайл успешно сохранён: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при экспорте: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }


    }
}