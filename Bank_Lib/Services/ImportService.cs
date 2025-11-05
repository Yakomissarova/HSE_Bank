using Bank_Lib.Data;
using Bank_Lib.Import;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Bank_Lib.Services
{
    public class ImportService : IImportService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IOperationRepository _operationRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ImportService(IAccountRepository accountRepository,
                           IOperationRepository operationRepository,
                           ICategoryRepository categoryRepository)
        {
            _accountRepository = accountRepository;
            _operationRepository = operationRepository;
            _categoryRepository = categoryRepository;
        }

        public void FullImport(string filePath)
        {
            // Базовая реализация - будет расширена
            if (Path.GetExtension(filePath).ToLower() == ".csv")
            {
                var accounts = ImportAccountsFromCsv(filePath);
                var categories = ImportCategoriesFromCsv(filePath);
                var operations = ImportOperationsFromCsv(filePath);
                
                foreach (var account in accounts) _accountRepository.Add(account);
                foreach (var category in categories) _categoryRepository.Add(category);
                foreach (var operation in operations) _operationRepository.Add(operation);
            }
        }

        public List<BankAccount> ImportAccountsFromCsv(string filePath)
        {
            // Заглушка
            return new List<BankAccount>();
        }

        public List<Category> ImportCategoriesFromCsv(string filePath)
        {
            // Заглушка
            return new List<Category>();
        }

        public List<Operation> ImportOperationsFromCsv(string filePath)
        {
            // Заглушка
            return new List<Operation>();
        }

        public void ImportFromJson(string filePath)
        {
            // Заглушка
        }

        public void ImportFromYaml(string filePath)
        {
            // Заглушка
        }
    }
}