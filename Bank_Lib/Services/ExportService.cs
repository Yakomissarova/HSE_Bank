using Bank_Lib.Data;
using Bank_Lib.Export;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using System.Collections.Generic;
using System.IO;

namespace Bank_Lib.Services
{
    public class ExportService : IExportService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IOperationRepository _operationRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ExportService(IAccountRepository accountRepository, 
                           IOperationRepository operationRepository,
                           ICategoryRepository categoryRepository)
        {
            _accountRepository = accountRepository;
            _operationRepository = operationRepository;
            _categoryRepository = categoryRepository;
        }

        public void ExportToCsv(string filePath)
        {
            var visitor = new CsvExportVisitor();
            ExportAllData(visitor);
            File.WriteAllText(filePath, visitor.GetResult());
        }

        public void ExportToJson(string filePath)
        {
            var visitor = new JsonExportVisitor();
            ExportAllData(visitor);
            File.WriteAllText(filePath, visitor.GetResult());
        }

        public void ExportToYaml(string filePath)
        {
            // Заглушка для YAML
            File.WriteAllText(filePath, "YAML export - в разработке");
        }

        public string ExportAccountsToCsv(List<BankAccount> accounts)
        {
            var visitor = new CsvExportVisitor();
            foreach (var account in accounts)
                visitor.Visit(account);
            return visitor.GetResult();
        }

        public string ExportOperationsToCsv(List<Operation> operations)
        {
            var visitor = new CsvExportVisitor();
            foreach (var operation in operations)
                visitor.Visit(operation);
            return visitor.GetResult();
        }

        public string ExportCategoriesToCsv(List<Category> categories)
        {
            var visitor = new CsvExportVisitor();
            foreach (var category in categories)
                visitor.Visit(category);
            return visitor.GetResult();
        }

        private void ExportAllData(IDataVisitor visitor)
        {
            var accounts = _accountRepository.GetAll();
            var operations = _operationRepository.GetAll();
            var categories = _categoryRepository.GetAll();

            foreach (var account in accounts) visitor.Visit(account);
            foreach (var operation in operations) visitor.Visit(operation);
            foreach (var category in categories) visitor.Visit(category);
        }
    }
}