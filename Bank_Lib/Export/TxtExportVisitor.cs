using System.Text;
using Bank_Lib.Models;

namespace Bank_Lib.Export
{
    public class TxtExportVisitor : IDataVisitor
    {
        private readonly StringBuilder _builder = new();

        public void Visit(BankAccount account)
        {
            _builder.AppendLine($"[СЧЁТ] {account.Name} | Баланс: {account.Balance:C}");
        }

        public void Visit(Category category)
        {
            _builder.AppendLine($"[КАТЕГОРИЯ] {category.Type}: {category.Name}");
        }

        public void Visit(Operation operation)
        {
            _builder.AppendLine($"[ОПЕРАЦИЯ] {operation.Type} {operation.Amount:C} | {operation.Description} | {operation.Date:dd.MM.yyyy}");
        }

        public void SaveToFile(string path)
            => File.WriteAllText(path, _builder.ToString());
    }
}