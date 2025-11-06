using Bank_Lib.Models;

namespace Bank_Lib.Factories
{
    public interface IServiceFactory
    {
        BankAccount CreateBankAccount(string name, decimal initialBalance = 0);
        Category CreateCategory(OperationType type, string name);
        Operation CreateOperation(OperationType type, decimal amount, BankAccount account, Category category, string description = null);
    }
}