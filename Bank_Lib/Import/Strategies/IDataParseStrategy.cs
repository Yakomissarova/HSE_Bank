using Bank_Lib.Models;
using System.Collections.Generic;

namespace Bank_Lib.Import.Strategies
{
    public interface IDataParseStrategy
    {
        List<BankAccount> ParseAccounts(string filePath);
        List<Operation> ParseOperations(string filePath);
        List<Category> ParseCategories(string filePath);
        bool CanHandle(string filePath);
    }
}