using Bank_Lib.Import.Strategies;
using Bank_Lib.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Bank_Lib.Import
{
    public abstract class DataImporterBase
    {
        protected IDataParseStrategy ParseStrategy { get; set; }

        // Шаблонный метод - фиксированный алгоритм импорта
        public void Import(string filePath)
        {
            ValidateFile(filePath);
            SelectParseStrategy(filePath);
            var data = ParseData(filePath);
            ValidateData(data);
            SaveData(data);
            LogImportResult(filePath);
        }

        // Шаги алгоритма с реализацией по умолчанию
        protected virtual void ValidateFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");
        }

        protected abstract void SelectParseStrategy(string filePath);

        protected virtual ImportData ParseData(string filePath)
        {
            return new ImportData
            {
                Accounts = ParseStrategy.ParseAccounts(filePath),
                Operations = ParseStrategy.ParseOperations(filePath),
                Categories = ParseStrategy.ParseCategories(filePath)
            };
        }

        protected virtual void ValidateData(ImportData data)
        {
            // Базовая валидация
            if (data.Accounts == null || data.Operations == null || data.Categories == null)
                throw new InvalidDataException("Некорректные данные в файле");
        }

        protected abstract void SaveData(ImportData data);

        protected virtual void LogImportResult(string filePath)
        {
            Console.WriteLine($"Импорт из {filePath} завершен успешно");
        }

        protected class ImportData
        {
            public List<BankAccount> Accounts { get; set; }
            public List<Operation> Operations { get; set; }
            public List<Category> Categories { get; set; }
        }
    }
}