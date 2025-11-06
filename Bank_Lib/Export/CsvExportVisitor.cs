using System.Text;
using Bank_Lib.Models;

namespace Bank_Lib.Export
{
    public class CsvExportVisitor : IDataVisitor
    {
        private readonly StringBuilder _builder = new();

        public void Visit(BankAccount account) => _builder.AppendLine($"Account;{account.Id};{account.Name};{account.Balance};{account.IsActive}");

        public void Visit(Category category) => _builder.AppendLine($"Category;{category.Id};{category.Name};{category.Type};{category.IsActive}");

        public void Visit(Operation operation) => _builder.AppendLine($"Operation;{operation.Id};{operation.Type};{operation.BankAccountId};{operation.CategoryId};{operation.Amount};{operation.Description};{operation.Date:yyyy-MM-dd}");

        public void SaveToFile(string path) => File.WriteAllText(path, _builder.ToString());
    }
}