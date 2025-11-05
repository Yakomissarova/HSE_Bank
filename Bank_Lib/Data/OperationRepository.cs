using Bank_Lib.Models;

namespace Bank_Lib.Data
{
    public class OperationRepository : IOperationRepository
    {
        private readonly List<Operation> _operations = new List<Operation>();
        private int _nextId = 1;

        public void Add(Operation operation)
        {
            operation.Id = _nextId++;
            _operations.Add(operation);
        }

        public void Update(Operation operation)
        {
            var existing = _operations.FirstOrDefault(o => o.Id == operation.Id);
            if (existing != null)
            {
                existing.Amount = operation.Amount;
                existing.Description = operation.Description;
                existing.CategoryId = operation.CategoryId;
                existing.Date = operation.Date;
            }
        }

        public void Delete(int id)
        {
            var operation = _operations.FirstOrDefault(o => o.Id == id);
            if (operation != null)
                _operations.Remove(operation);
        }

        public Operation GetById(int id) => _operations.FirstOrDefault(o => o.Id == id);

        public List<Operation> GetAll() => new List<Operation>(_operations);

        public List<Operation> GetByAccountId(int accountId) => 
            _operations.Where(o => o.BankAccountId == accountId).ToList();

        public List<Operation> GetByPeriod(DateTime startDate, DateTime endDate) => 
            _operations.Where(o => o.Date >= startDate && o.Date <= endDate).ToList();

        public List<Operation> GetByCategory(int categoryId) => 
            _operations.Where(o => o.CategoryId == categoryId).ToList();
    }
}