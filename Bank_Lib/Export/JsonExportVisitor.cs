using Bank_Lib.Models;
using System.Text;
using System.Text.Json;

namespace Bank_Lib.Export
{
    public class JsonExportVisitor : IDataVisitor
    {
        private readonly StringBuilder _jsonBuilder = new StringBuilder();
        private bool _firstElement = true;

        public JsonExportVisitor()
        {
            _jsonBuilder.Append("{\"FinancialData\":{");
        }

        public void Visit(BankAccount account)
        {
            if (!_firstElement) _jsonBuilder.Append(",");
            _jsonBuilder.Append($"\"Account_{account.Id}\":");
            _jsonBuilder.Append(JsonSerializer.Serialize(account));
            _firstElement = false;
        }

        public void Visit(Operation operation)
        {
            if (!_firstElement) _jsonBuilder.Append(",");
            _jsonBuilder.Append($"\"Operation_{operation.Id}\":");
            _jsonBuilder.Append(JsonSerializer.Serialize(operation));
            _firstElement = false;
        }

        public void Visit(Category category)
        {
            if (!_firstElement) _jsonBuilder.Append(",");
            _jsonBuilder.Append($"\"Category_{category.Id}\":");
            _jsonBuilder.Append(JsonSerializer.Serialize(category));
            _firstElement = false;
        }

        public string GetResult()
        {
            _jsonBuilder.Append("}}");
            return _jsonBuilder.ToString();
        }
    }
}