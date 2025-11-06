using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Commands
{
    public class ExportDataCommand : ICommand
    {
        private readonly IExportService _exportService;
        private readonly string _format;
        private readonly string _filePath;

        public string Description => $"Экспорт данных в {_format.ToUpper()}";

        public ExportDataCommand(IExportService exportService, string format, string filePath)
        {
            _exportService = exportService;
            _format = format;
            _filePath = filePath;
        }

        public void Execute()
        {
            _exportService.ExportAll(_format, _filePath);
        }

        public void Undo()
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
                Console.WriteLine($"Файл {_filePath} был удалён (откат экспорта).");
            }
            else
            {
                Console.WriteLine("Файл для отката не найден.");
            }
        }
    }
}