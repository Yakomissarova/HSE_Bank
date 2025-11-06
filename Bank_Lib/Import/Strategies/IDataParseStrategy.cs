using Bank_Lib.Models;

namespace Bank_Lib.Import
{
    public interface IDataParseStrategy
    {
        BankData Parse(string filePath);
    }
}