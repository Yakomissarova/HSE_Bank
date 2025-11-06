using System.Text.Json;
using Bank_Lib.Models;

namespace Bank_Lib.Export
{
    public class JsonExportVisitor : IDataVisitor
    {
        private readonly BankData _data = new();

        public void Visit(BankAccount account) => _data.Accounts.Add(account);
        public void Visit(Category category) => _data.Categories.Add(category);
        public void Visit(Operation operation) => _data.Operations.Add(operation);

        public void SaveToFile(string path)
        {
            var json = JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}