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
            BankAccount existing = null;
            for (int i = 0; i < _accounts.Count; i++)
            {
                if (_accounts[i].Id == account.Id)
                {
                    existing = _accounts[i];
                    break;
                }
            }

            if (existing != null)
            {
                existing.Name = account.Name;
                existing.Balance = account.Balance;
                existing.IsActive = account.IsActive;
            }
        }

        public void Delete(int id)
        {
            BankAccount accountToRemove = null;
            for (int i = 0; i < _accounts.Count; i++)
            {
                if (_accounts[i].Id == id)
                {
                    accountToRemove = _accounts[i];
                    break;
                }
            }

            if (accountToRemove != null)
                _accounts.Remove(accountToRemove);
        }

        public BankAccount GetById(int id)
        {
            for (int i = 0; i < _accounts.Count; i++)
            {
                if (_accounts[i].Id == id)
                    return _accounts[i];
            }
            return null;
        }

        public List<BankAccount> GetActiveAccounts()
        {
            var result = new List<BankAccount>();
            for (int i = 0; i < _accounts.Count; i++)
            {
                if (_accounts[i].IsActive)
                    result.Add(_accounts[i]);
            }
            return result;
        }

        public List<BankAccount> GetAll()
        {
            return new List<BankAccount>(_accounts);
        }
    }
}
