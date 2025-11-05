using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using System;
using Bank_Lib.Facades;

namespace Bank_Lib.Commands
{
    public class AddOperationCommand : ICommand
    {
        private readonly OperationFacade _operationFacade;
        private readonly OperationType _type;
        private readonly decimal _amount;
        private readonly int _accountId;
        private readonly int _categoryId;
        private readonly string _description;
        private Operation _createdOperation;

        public string Description => $"Добавление операции {_type} на {_amount:C}";

        public AddOperationCommand(OperationFacade operationFacade, OperationType type, 
            decimal amount, int accountId, int categoryId, string description = null)
        {
            _operationFacade = operationFacade;
            _type = type;
            _amount = amount;
            _accountId = accountId;
            _categoryId = categoryId;
            _description = description;
        }

        public void Execute()
        {
            _createdOperation = _operationFacade.CreateOperation(_type, _amount, _accountId, _categoryId, _description);
            Console.WriteLine($"Операция создана: {_createdOperation.Type} на {_createdOperation.Amount:C}");
        }

        public void Undo()
        {
            if (_createdOperation != null)
            {
                _operationFacade.DeleteOperation(_createdOperation.Id);
                Console.WriteLine($"Операция на {_createdOperation.Amount:C} удалена");
                _createdOperation = null;
            }
        }
    }
}