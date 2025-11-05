namespace Bank_Lib.Commands;
using Bank_Lib.Facades;

public class TransferBetweenAccountsCommand : ICommand
{
    private readonly AccountFacade _accountFacade;
    private readonly int _fromAccountId;
    private readonly int _toAccountId;
    private readonly decimal _amount;
    private readonly string _description;
    private bool _transferCompleted;

    public string Description => $"Перевод {_amount:C} со счета {_fromAccountId} на счет {_toAccountId}";

    public TransferBetweenAccountsCommand(AccountFacade accountFacade, int fromAccountId, int toAccountId, decimal amount, string description = "")
    {
        _accountFacade = accountFacade;
        _fromAccountId = fromAccountId;
        _toAccountId = toAccountId;
        _amount = amount;
        _description = description;
    }

    public void Execute()
    {
        _accountFacade.Transfer(_fromAccountId, _toAccountId, _amount, _description);
        _transferCompleted = true;
        Console.WriteLine($"Перевод выполнен: {_amount:C} со счета {_fromAccountId} на счет {_toAccountId}");
    }

    public void Undo()
    {
        if (_transferCompleted)
        {
            // Обратный перевод для отмены
            _accountFacade.Transfer(_toAccountId, _fromAccountId, _amount, $"Отмена: {_description}");
            Console.WriteLine($"Перевод отменен: {_amount:C} возвращено со счета {_toAccountId} на счет {_fromAccountId}");
        }
    }
}