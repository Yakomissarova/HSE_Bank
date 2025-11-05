using Bank_Lib.Models;

namespace Bank_Lib.Export
{
    public interface IDataVisitor
    {
        void Visit(BankAccount account);
        void Visit(Operation operation);
        void Visit(Category category);
        string GetResult();
    }
}