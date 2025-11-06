using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Commands
{
    public class ImportDataCommand : ICommand
    {
        private readonly IImportService _importService;
        private readonly string _format;
        private readonly string _filePath;

        public string Description => $"Импорт данных из {_format.ToUpper()}";

        public ImportDataCommand(IImportService importService, string format, string filePath)
        {
            _importService = importService;
            _format = format;
            _filePath = filePath;
        }

        public void Execute()
        {
            _importService.SetFormat(_format);
            _importService.Import(_filePath);
        }

        public void Undo()
        {
            // Так как при импорте данные добавляются, а не перезаписываются, удалять данные придется вручную.
            Console.WriteLine("Откат импорта невозможен (требуется ручное удаление данных).");
        }
    }
}