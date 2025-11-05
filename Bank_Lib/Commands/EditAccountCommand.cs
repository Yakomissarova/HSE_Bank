using Bank_Lib.Facades;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Commands
{
    public class EditAccountCommand : ICommand
    {
        private readonly AccountFacade _accountFacade;
        private readonly int _accountId;
        private readonly string _newName;
        private string _oldName;
        private bool _accountExists;

        public string Description => $"Редактирование счета ID:{_accountId}";

        public EditAccountCommand(AccountFacade accountFacade, int accountId, string newName)
        {
            _accountFacade = accountFacade;
            _accountId = accountId;
            _newName = newName;
        }

        public void Execute()
        {
            var account = _accountFacade.GetAccount(_accountId);
            if (account == null)
            {
                Console.WriteLine($"Счет с ID {_accountId} не найден");
                _accountExists = false;
                return;
            }

            _accountExists = true;
            _oldName = account.Name;
        
            _accountFacade.UpdateAccount(_accountId, _newName);
            Console.WriteLine($"Счет обновлен: '{_oldName}' -> '{_newName}'");
        }

        public void Undo()
        {
            if (_accountExists && _oldName != null)
            {
                _accountFacade.UpdateAccount(_accountId, _oldName);
                Console.WriteLine($"Восстановлено имя счета: '{_newName}' -> '{_oldName}'");
            }
        }
    }
}