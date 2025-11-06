

namespace Bank_Lib.Observers
{
    // Запись в файл всех выполненных команд
    public class FileLoggerObserver : IObserver
    {
        private readonly string _logFile;

        public FileLoggerObserver()
        {
            var exportDir = Path.Combine(AppContext.BaseDirectory, "../../../..", "ExportFiles");
            Directory.CreateDirectory(exportDir);
            _logFile = Path.Combine(exportDir, "log.txt");
        }

        public void Update(string message)
        {
            var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\n";
            File.AppendAllText(_logFile, logMessage);
        }
    }
}