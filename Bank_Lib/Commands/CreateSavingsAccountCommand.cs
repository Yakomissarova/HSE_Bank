namespace Bank_Lib.Commands;
using Bank_Lib.Facades;
using Bank_Lib.Models;

public class CreateSavingsAccountCommand : ICommand
{
    private readonly AccountFacade _accountFacade;
    private readonly string _name;
    private readonly decimal _initialDeposit;
    private BankAccount _createdAccount;

    public string Description => $"Создание накопительного счета '{_name}' с взносом {_initialDeposit:C}";

    public CreateSavingsAccountCommand(AccountFacade accountFacade, string name, decimal initialDeposit = 0)
    {
        _accountFacade = accountFacade;
        _name = name;
        _initialDeposit = initialDeposit;
    }

    public void Execute()
    {
        _createdAccount = _accountFacade.CreateSavingsAccount(_name, _initialDeposit);
        Console.WriteLine($"Накопительный счет создан: {_createdAccount.Name}, баланс: {_createdAccount.Balance:C}");
    }

    public void Undo()
    {
        if (_createdAccount != null)
        {
            _accountFacade.DeleteAccount(_createdAccount.Id);
            Console.WriteLine($"Накопительный счет '{_createdAccount.Name}' удален");
            _createdAccount = null;
        }
    }
}