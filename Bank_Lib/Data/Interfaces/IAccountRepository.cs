using Bank_Lib.Models;

namespace Bank_Lib.Data
{
    public interface IAccountRepository
    {
        void Add(BankAccount account);
        void Update(BankAccount account);
        void Delete(int id);
        BankAccount GetById(int id);
        List<BankAccount> GetActiveAccounts();
        List<BankAccount> GetAll();
    }
}