namespace Bank_Lib.Commands;
using Bank_Lib.Facades;
using Bank_Lib.Models;

public class AddSalaryCommand : ICommand
{
    private readonly OperationFacade _operationFacade;
    private readonly int _accountId;
    private readonly decimal _amount;
    private readonly string _period;
    private Operation _createdOperation;

    public string Description => $"Начисление зарплаты {_amount:C} на счет {_accountId}";

    public AddSalaryCommand(OperationFacade operationFacade, int accountId, decimal amount, string period = "")
    {
        _operationFacade = operationFacade;
        _accountId = accountId;
        _amount = amount;
        _period = period;
    }

    public void Execute()
    {
        _createdOperation = _operationFacade.AddSalary(_accountId, _amount, _period);
        Console.WriteLine($"Зарплата начислена: {_amount:C} на счет {_accountId}");
    }

    public void Undo()
    {
        if (_createdOperation != null)
        {
            _operationFacade.DeleteOperation(_createdOperation.Id);
            Console.WriteLine($"Начисление зарплаты {_amount:C} отменено");
        }
    }
}