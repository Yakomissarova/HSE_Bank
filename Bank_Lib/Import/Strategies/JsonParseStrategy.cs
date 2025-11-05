using Bank_Lib.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Bank_Lib.Import.Strategies
{
    public class JsonParseStrategy : IDataParseStrategy
    {
        public List<BankAccount> ParseAccounts(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<JsonData>(json);
            return data?.Accounts ?? new List<BankAccount>();
        }

        public List<Operation> ParseOperations(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<JsonData>(json);
            return data?.Operations ?? new List<Operation>();
        }

        public List<Category> ParseCategories(string filePath)
        {
            var json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<JsonData>(json);
            return data?.Categories ?? new List<Category>();
        }

        public bool CanHandle(string filePath) => 
            Path.GetExtension(filePath).ToLower() == ".json";

        private class JsonData
        {
            public List<BankAccount> Accounts { get; set; }
            public List<Operation> Operations { get; set; }
            public List<Category> Categories { get; set; }
        }
    }
}