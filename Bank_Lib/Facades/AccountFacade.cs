using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Facades
{
    public class AccountFacade
    {
        private readonly IAccountService _accountService;
        private readonly IOperationService _operationService;
        private readonly ICategoryService _categoryService;

        public AccountFacade(
            IAccountService accountService,
            IOperationService operationService,
            ICategoryService categoryService)
        {
            _accountService = accountService;
            _operationService = operationService;
            _categoryService = categoryService;
        }

        // Базовые операции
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

        // Бизнес-сценарии
        public BankAccount CreateSavingsAccount(string name, decimal initialDeposit = 0)
        {
            if (initialDeposit < 1000)
            {
                throw new ArgumentException("Минимальный взнос для накопительного счета: 1000 руб.");
            }

            return CreateAccount($"[Накопительный] {name}", initialDeposit);
        }

        public void Transfer(int fromAccountId, int toAccountId, decimal amount, string description = "")
        {
            if (fromAccountId <= 0 || toAccountId <= 0)
            {
                throw new ArgumentException("Некорректный ID счета.");
            }

            if (fromAccountId == toAccountId)
            {
                throw new ArgumentException("Счет отправителя и получателя не могут совпадать.");
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Сумма перевода должна быть положительной.");
            }

            var transferOutCategory = GetOrCreateCategory("Переводы (исходящие)", OperationType.Expense);
            var transferInCategory  = GetOrCreateCategory("Переводы (входящие)", OperationType.Income);

            Operation expenseOperation = null;
            try
            {
                expenseOperation = _operationService.CreateOperation(OperationType.Expense, amount, fromAccountId, transferOutCategory.Id, $"Перевод: {description}");

                _operationService.CreateOperation(OperationType.Income, amount, toAccountId, transferInCategory.Id, $"Поступление: {description}");
            }
            catch (Exception ex)
            {
                if (expenseOperation != null)
                {
                    try { _operationService.DeleteOperation(expenseOperation.Id); }
                    catch (Exception rollbackEx)
                    {
                        throw new InvalidOperationException(
                            $"Ошибка перевода: {ex.Message}. " +
                            $"Попытка отката также неудачна: {rollbackEx.Message}");
                    }
                }
                throw new InvalidOperationException($"Ошибка при переводе: {ex.Message}");
            }
        }

        public decimal GetTotalBalance()
            => _accountService.GetAllAccounts().Sum(a => a.Balance);

        private Category GetOrCreateCategory(string name, OperationType type)
            => _categoryService.GetCategoriesByType(type).FirstOrDefault(c => c.Name == name)
               ?? _categoryService.CreateCategory(type, name);
    }
}
