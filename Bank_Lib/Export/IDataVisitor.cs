using Bank_Lib.Models;

namespace Bank_Lib.Export
{
    public interface IDataVisitor
    {
        void Visit(BankAccount account);
        void Visit(Category category);
        void Visit(Operation operation);
        void SaveToFile(string path);
    }
}