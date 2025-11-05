using Bank_Lib.Facades;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Commands
{
    public class EditOperationCommand : ICommand
    {
        private readonly OperationFacade _operationFacade;
        private readonly int _operationId;
        private readonly decimal _newAmount;
        private readonly string _newDescription;
        private readonly int _newCategoryId;
        private decimal _oldAmount;
        private string _oldDescription;
        private int _oldCategoryId;

        public string Description => $"Редактирование операции ID:{_operationId}";

        public EditOperationCommand(OperationFacade operationFacade, int operationId, 
            decimal newAmount, string newDescription, int newCategoryId)
        {
            _operationFacade = operationFacade;
            _operationId = operationId;
            _newAmount = newAmount;
            _newDescription = newDescription;
            _newCategoryId = newCategoryId;
        }

        public void Execute()
        {
            var operation = _operationFacade.GetOperation(_operationId);
            _oldAmount = operation.Amount;
            _oldDescription = operation.Description;
            _oldCategoryId = operation.CategoryId;
            
            _operationFacade.UpdateOperation(_operationId, _newAmount, _newDescription, _newCategoryId);
            Console.WriteLine($"Операция обновлена: сумма {_oldAmount:C} -> {_newAmount:C}");
        }

        public void Undo()
        {
            _operationFacade.UpdateOperation(_operationId, _oldAmount, _oldDescription, _oldCategoryId);
            Console.WriteLine($"Операция восстановлена: сумма {_newAmount:C} -> {_oldAmount:C}");
        }
    }
}