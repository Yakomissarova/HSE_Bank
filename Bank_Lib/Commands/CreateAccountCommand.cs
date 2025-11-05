using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using System;
using Bank_Lib.Facades;

namespace Bank_Lib.Commands
{
    public class CreateAccountCommand : ICommand
    {
        private readonly AccountFacade _accountFacade;
        private readonly string _name;
        private readonly decimal _initialBalance;
        private BankAccount _createdAccount;

        public string Description => $"Создание счета '{_name}'";

        public CreateAccountCommand(AccountFacade accountFacade, string name, decimal initialBalance = 0)
        {
            _accountFacade = accountFacade;
            _name = name;
            _initialBalance = initialBalance;
        }

        public void Execute()
        {
            _createdAccount = _accountFacade.CreateAccount(_name, _initialBalance);
            Console.WriteLine($"Счет создан: {_createdAccount.Name}, баланс: {_createdAccount.Balance:C}");
        }

        public void Undo()
        {
            if (_createdAccount != null)
            {
                _accountFacade.DeleteAccount(_createdAccount.Id);
                Console.WriteLine($"Счет '{_createdAccount.Name}' удален");
                _createdAccount = null;
            }
        }
    }
}