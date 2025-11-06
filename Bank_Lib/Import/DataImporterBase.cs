using Bank_Lib.Models;

namespace Bank_Lib.Import
{
    public abstract class DataImporterBase
    {
        protected readonly IDataParseStrategy _strategy;

        protected DataImporterBase(IDataParseStrategy strategy)
        {
            _strategy = strategy;
        }

        //Шаблонный метод
        public void Import(string filePath)
        {
            ValidateFile(filePath);

            string content = ReadFile(filePath);

            var data = Parse(content);

            SaveData(data);

            OnImportCompleted(filePath);
        }
        // Виртуальные методы
        protected void ValidateFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");
        }

        protected string ReadFile(string filePath)
        {
            return File.ReadAllText(filePath);
        }

        protected BankData Parse(string content)
        {
            return _strategy.Parse(content);
        }

        // Абстрактный метод — реализация откладывается до конкретного наследника
        protected abstract void SaveData(BankData data);

        protected void OnImportCompleted(string path)
        {
            Console.WriteLine($"Импорт завершен успешно: {path}");
        }
    }
}