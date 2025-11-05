using Bank_Lib.Models;

namespace Bank_Lib.Data
{
    public interface IOperationRepository
    {
        void Add(Operation operation);
        void Update(Operation operation);
        void Delete(int id);
        Operation GetById(int id);
        List<Operation> GetAll();
        List<Operation> GetByAccountId(int accountId);
        List<Operation> GetByPeriod(DateTime startDate, DateTime endDate);
        List<Operation> GetByCategory(int categoryId);
    }
}