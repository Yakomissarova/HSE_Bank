using Bank_Lib.Models;

namespace Bank_Lib.Services.Interfaces
{
    public interface IAccountService
    {
        BankAccount CreateAccount(string name, decimal initialBalance = 0);
        void UpdateAccount(int id, string name);
        void DeleteAccount(int id);
        BankAccount GetAccount(int id);
        List<BankAccount> GetAllAccounts();
        decimal GetAccountBalance(int id);
        void RecalculateBalance(int accountId);
    }
}