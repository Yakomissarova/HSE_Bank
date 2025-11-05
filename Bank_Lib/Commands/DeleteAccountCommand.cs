using Bank_Lib.Facades;
using Bank_Lib.Services.Interfaces;
using Bank_Lib.Models;

namespace Bank_Lib.Commands
{
    public class DeleteAccountCommand : ICommand
    {
        private readonly AccountFacade _accountFacade;
        private readonly int _accountId;
        private BankAccount _deletedAccount;

        public string Description => $"Удаление счета ID:{_accountId}";

        public DeleteAccountCommand(AccountFacade accountFacade, int accountId)
        {
            _accountFacade = accountFacade;
            _accountId = accountId;
        }

        public void Execute()
        {
            _deletedAccount = _accountFacade.GetAccount(_accountId);
            _accountFacade.DeleteAccount(_accountId);
            Console.WriteLine($"Счет '{_deletedAccount.Name}' помечен как неактивный");
        }

        public void Undo()
        {
            if (_deletedAccount != null)
            {
                _deletedAccount.IsActive = true;
                _accountFacade.UpdateAccount(_accountId, _deletedAccount.Name);
                Console.WriteLine($"Счет '{_deletedAccount.Name}' восстановлен");
            }
        }
    }
}