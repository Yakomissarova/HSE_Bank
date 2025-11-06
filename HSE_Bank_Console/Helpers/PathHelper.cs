namespace HSE_Bank_Console.Helpers
{
    // Все данные экспорта будут лежать в папке ExportFiles на уровне с .sln (импорт производится оттуда же)
    public static class PathHelper
    {
        public static string GetSolutionDirectory()
        {
            var baseDir = AppContext.BaseDirectory; 
            var dir = Directory.GetParent(baseDir)?.Parent?.Parent?.Parent?.Parent?.FullName;

            if (dir == null)
                throw new DirectoryNotFoundException("Не удалось определить путь к корню решения.");

            return dir;
        }

        public static string GetExportDirectory()
        {
            var solutionDir = GetSolutionDirectory();
            var exportDir = Path.Combine(solutionDir, "ExportFiles");
            Directory.CreateDirectory(exportDir);
            return exportDir;
        }
    }
}