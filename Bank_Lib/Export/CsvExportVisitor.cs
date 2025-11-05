using Bank_Lib.Models;
using System.Text;

namespace Bank_Lib.Export
{
    public class CsvExportVisitor : IDataVisitor
    {
        private readonly StringBuilder _csvBuilder = new StringBuilder();

        public CsvExportVisitor()
        {
            _csvBuilder.AppendLine("Type,Id,Name,Balance/Amount,Date,Description,AccountId,CategoryId");
        }

        public void Visit(BankAccount account)
        {
            _csvBuilder.AppendLine($"Account,{account.Id},{account.Name},{account.Balance},,,,");
        }

        public void Visit(Operation operation)
        {
            _csvBuilder.AppendLine($"Operation,{operation.Id},,{operation.Amount},{operation.Date:yyyy-MM-dd},{operation.Description},{operation.BankAccountId},{operation.CategoryId}");
        }

        public void Visit(Category category)
        {
            _csvBuilder.AppendLine($"Category,{category.Id},{category.Name},,,,,");
        }

        public string GetResult() => _csvBuilder.ToString();
    }
}