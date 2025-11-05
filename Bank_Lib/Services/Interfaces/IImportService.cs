using Bank_Lib.Models;
using System.Collections.Generic;

namespace Bank_Lib.Services.Interfaces
{
    public interface IImportService
    {
        List<BankAccount> ImportAccountsFromCsv(string filePath);
        List<Operation> ImportOperationsFromCsv(string filePath);
        List<Category> ImportCategoriesFromCsv(string filePath);
        void ImportFromJson(string filePath);
        void ImportFromYaml(string filePath);
        void FullImport(string filePath); // автоматическое определение формата
    }
}