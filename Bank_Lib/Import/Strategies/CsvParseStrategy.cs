using Bank_Lib.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Bank_Lib.Import.Strategies
{
    public class CsvParseStrategy : IDataParseStrategy
    {
        public List<BankAccount> ParseAccounts(string filePath)
        {
            var accounts = new List<BankAccount>();
            var lines = File.ReadAllLines(filePath).Skip(1); // Пропускаем заголовок
            
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 3 && parts[0] == "Account")
                {
                    accounts.Add(new BankAccount
                    {
                        Id = int.Parse(parts[1]),
                        Name = parts[2],
                        Balance = decimal.Parse(parts[3])
                    });
                }
            }
            
            return accounts;
        }

        public List<Operation> ParseOperations(string filePath)
        {
            var operations = new List<Operation>();
            var lines = File.ReadAllLines(filePath).Skip(1);
            
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 7 && parts[0] == "Operation")
                {
                    operations.Add(new Operation
                    {
                        Id = int.Parse(parts[1]),
                        Amount = decimal.Parse(parts[3]),
                        Date = System.DateTime.Parse(parts[4]),
                        Description = parts[5],
                        BankAccountId = int.Parse(parts[6]),
                        CategoryId = int.Parse(parts[7])
                    });
                }
            }
            
            return operations;
        }

        public List<Category> ParseCategories(string filePath)
        {
            var categories = new List<Category>();
            var lines = File.ReadAllLines(filePath).Skip(1);
            
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 3 && parts[0] == "Category")
                {
                    categories.Add(new Category
                    {
                        Id = int.Parse(parts[1]),
                        Name = parts[2]
                    });
                }
            }
            
            return categories;
        }

        public bool CanHandle(string filePath) => 
            Path.GetExtension(filePath).ToLower() == ".csv";
    }
}