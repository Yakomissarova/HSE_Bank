using Bank_Lib.Models;
using System.Collections.Generic;

namespace Bank_Lib.Services.Interfaces
{
    public interface IExportService
    {
        void ExportToCsv(string filePath);
        void ExportToJson(string filePath);
        void ExportToYaml(string filePath);
        string ExportAccountsToCsv(List<BankAccount> accounts);
        string ExportOperationsToCsv(List<Operation> operations);
        string ExportCategoriesToCsv(List<Category> categories);
    }
}