using Bank_Lib.Models;

namespace Bank_Lib.Data
{
    public class AccountRepository : IAccountRepository
    {
        private readonly List<BankAccount> _accounts = new();
        private int _nextId = 1;

        public void Add(BankAccount account)
        {
            account.Id = _nextId++;
            _accounts.Add(account);
        }

        public void Update(BankAccount account)
        {
            var existing = _accounts.FirstOrDefault(a => a.Id == account.Id);
            if (existing != null)
            {
                existing.Name = account.Name;
                existing.Balance = account.Balance;
                existing.IsActive = account.IsActive;
            }
        }

        public void Delete(int id)
        {
            var account = _accounts.FirstOrDefault(a => a.Id == id);
            if (account != null)
                _accounts.Remove(account);
        }

        public BankAccount GetById(int id) => _accounts.FirstOrDefault(a => a.Id == id);

        public List<BankAccount> GetActiveAccounts() => _accounts.Where(a => a.IsActive).ToList();
        
        public List<BankAccount> GetAll() => new(_accounts);
    }
}