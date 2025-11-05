using Bank_Lib.Facades;
using Bank_Lib.Services.Interfaces;
using Bank_Lib.Models;

namespace Bank_Lib.Commands
{
    public class DeleteOperationCommand : ICommand
    {
        private readonly OperationFacade _operationFacade;
        private readonly int _operationId;
        private Operation _deletedOperation;

        public string Description => $"Удаление операции ID:{_operationId}";

        public DeleteOperationCommand(OperationFacade operationFacade, int operationId)
        {
            _operationFacade = operationFacade;
            _operationId = operationId;
        }

        public void Execute()
        {
            _deletedOperation = _operationFacade.GetOperation(_operationId);
            _operationFacade.DeleteOperation(_operationId);
            Console.WriteLine($"Операция на {_deletedOperation.Amount:C} удалена");
        }

        public void Undo()
        {
            if (_deletedOperation != null)
            {
                _operationFacade.CreateOperation(
                    _deletedOperation.Type,
                    _deletedOperation.Amount,
                    _deletedOperation.BankAccountId,
                    _deletedOperation.CategoryId,
                    _deletedOperation.Description
                );
                Console.WriteLine($"Операция на {_deletedOperation.Amount:C} восстановлена");
            }
        }
    }
}