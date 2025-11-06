using System.Text.Json;
using Bank_Lib.Models;

namespace Bank_Lib.Import.Strategies
{
    public class JsonParseStrategy : IDataParseStrategy
    {
        public BankData Parse(string fileContent)
        {
            return JsonSerializer.Deserialize<BankData>(fileContent) ?? new BankData();
        }
    }
}