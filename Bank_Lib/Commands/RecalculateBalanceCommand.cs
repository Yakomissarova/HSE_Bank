using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Commands
{
    public class RecalculateBalanceCommand : ICommand
    {
        private readonly IAccountService _accountService;
        private readonly int _accountId;
        private decimal _oldBalance;

        public string Description => $"Пересчет баланса счета ID:{_accountId}";

        public RecalculateBalanceCommand(IAccountService accountService, int accountId)
        {
            _accountService = accountService;
            _accountId = accountId;
        }

        public void Execute()
        {
            var account = _accountService.GetAccount(_accountId);
            _oldBalance = account.Balance;
            
            _accountService.RecalculateBalance(_accountId);
            
            var newAccount = _accountService.GetAccount(_accountId);
            Console.WriteLine($"Баланс пересчитан: {_oldBalance:C} -> {newAccount.Balance:C}");
        }

        public void Undo()
        {
            var account = _accountService.GetAccount(_accountId);
            account.Balance = _oldBalance;
            // Здесь нужно обновить счет через репозиторий
            Console.WriteLine($"Баланс восстановлен: {account.Balance:C} -> {_oldBalance:C}");
        }
    }
}