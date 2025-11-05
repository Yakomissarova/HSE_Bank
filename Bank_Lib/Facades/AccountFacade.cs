using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Facades
{
    public class AccountFacade
    {
        private readonly IAccountService _accountService;
        private readonly IOperationService _operationService;
        private readonly ICategoryService _categoryService;

        public AccountFacade(IAccountService accountService, IOperationService operationService, ICategoryService categoryService)
        {
            _accountService = accountService;
            _operationService = operationService;
            _categoryService = categoryService;
        }

        // БАЗОВЫЕ ОПЕРАЦИИ (для команд)
        public BankAccount CreateAccount(string name, decimal initialBalance = 0)
            => _accountService.CreateAccount(name, initialBalance);

        public void UpdateAccount(int id, string newName)
            => _accountService.UpdateAccount(id, newName);

        public void DeleteAccount(int id)
            => _accountService.DeleteAccount(id);

        public BankAccount GetAccount(int id)
            => _accountService.GetAccount(id);

        public BankAccount GetAccountByName(string name)
            => _accountService.GetAllAccounts().FirstOrDefault(a => a.Name == name);

        public List<BankAccount> GetAllAccounts()
            => _accountService.GetAllAccounts();

        public void RecalculateBalance(int accountId)
            => _accountService.RecalculateBalance(accountId);

        // БИЗНЕС-СЦЕНАРИИ (для удобства)
        public BankAccount CreateSavingsAccount(string name, decimal initialDeposit = 0)
        {
            if (initialDeposit < 1000)
                throw new ArgumentException("Минимальный взнос для накопительного счета: 1000 руб");
            return CreateAccount($"[Накопительный] {name}", initialDeposit);
        }

        public void Transfer(int fromAccountId, int toAccountId, decimal amount, string description = "")
        {
            // Создаем две разные категории для перевода
            var transferOutCategory = GetOrCreateCategory("Переводы (исходящие)", OperationType.Expense);
            var transferInCategory = GetOrCreateCategory("Переводы (входящие)", OperationType.Income);
    
            _operationService.CreateOperation(
                OperationType.Expense, 
                amount, 
                fromAccountId, 
                transferOutCategory.Id, 
                $"Перевод: {description}"
            );

            _operationService.CreateOperation(
                OperationType.Income, 
                amount, 
                toAccountId, 
                transferInCategory.Id, 
                $"Поступление: {description}"
            );
        }

        public decimal GetTotalBalance()
        {
            decimal sum = 0;
            foreach (var account in _accountService.GetAllAccounts())
            {
                sum += account.Balance;
            }
            return sum;
        }

        private Category GetOrCreateCategory(string name, OperationType type)
        {
            return _categoryService.GetCategoriesByType(type)
                .FirstOrDefault(c => c.Name == name)
                ?? _categoryService.CreateCategory(type, name);
        }
    }
}