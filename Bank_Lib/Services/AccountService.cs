using Bank_Lib.Data;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IOperationRepository _operationRepository;

        public AccountService(IAccountRepository accountRepository, IOperationRepository operationRepository)
        {
            _accountRepository = accountRepository;
            _operationRepository = operationRepository;
        }

        public BankAccount CreateAccount(string name, decimal initialBalance = 0)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название счета не может быть пустым");

            if (initialBalance < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным");

            var account = new BankAccount(name, initialBalance);
            _accountRepository.Add(account);
            return account;
        }

        public void UpdateAccount(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название счета не может быть пустым");

            var account = _accountRepository.GetById(id);
            if (account == null)
                throw new ArgumentException("Счет не найден");

            account.Name = name;
            _accountRepository.Update(account);
        }

        public void DeleteAccount(int id)
        {
            var account = _accountRepository.GetById(id);
            if (account == null) return;

            // SOFT DELETE - помечаем как неактивный
            account.IsActive = false;
            _accountRepository.Update(account);
        }

        public BankAccount GetAccount(int id) => _accountRepository.GetById(id);

        public List<BankAccount> GetAllAccounts() => _accountRepository.GetAll().Where(a => a.IsActive).ToList();
        
        public decimal GetAccountBalance(int id)
        {
            var account = _accountRepository.GetById(id);
            return account?.Balance ?? 0;
        }

        public void RecalculateBalance(int accountId)
        {
            var account = _accountRepository.GetById(accountId);
            if (account == null) return;

            var operations = _operationRepository.GetByAccountId(accountId);
            var newBalance = operations.Sum(op => op.Type == OperationType.Income ? op.Amount : -op.Amount);
            
            account.Balance = newBalance;
            _accountRepository.Update(account);
        }
    }
}