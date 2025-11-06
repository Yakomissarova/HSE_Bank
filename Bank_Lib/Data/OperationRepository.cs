using Bank_Lib.Models;

namespace Bank_Lib.Data
{
    public class OperationRepository : IOperationRepository
    {
        private readonly List<Operation> _operations = new();
        private int _nextId = 1;

        public void Add(Operation operation)
        {
            operation.Id = _nextId++;
            _operations.Add(operation);
        }

        public void Update(Operation operation)
        {
            Operation existing = null;
            for (int i = 0; i < _operations.Count; i++)
            {
                if (_operations[i].Id == operation.Id)
                {
                    existing = _operations[i];
                    break;
                }
            }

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
            Operation toRemove = null;
            for (int i = 0; i < _operations.Count; i++)
            {
                if (_operations[i].Id == id)
                {
                    toRemove = _operations[i];
                    break;
                }
            }

            if (toRemove != null)
                _operations.Remove(toRemove);
        }

        public Operation GetById(int id)
        {
            for (int i = 0; i < _operations.Count; i++)
            {
                if (_operations[i].Id == id)
                    return _operations[i];
            }
            return null;
        }

        public List<Operation> GetAll()
        {
            return new List<Operation>(_operations);
        }

        public List<Operation> GetByAccountId(int accountId)
        {
            var result = new List<Operation>();
            for (int i = 0; i < _operations.Count; i++)
            {
                if (_operations[i].BankAccountId == accountId)
                    result.Add(_operations[i]);
            }
            return result;
        }

        public List<Operation> GetByPeriod(DateTime startDate, DateTime endDate)
        {
            var result = new List<Operation>();
            for (int i = 0; i < _operations.Count; i++)
            {
                var op = _operations[i];
                if (op.Date >= startDate && op.Date <= endDate)
                    result.Add(op);
            }
            return result;
        }

        public List<Operation> GetByCategory(int categoryId)
        {
            var result = new List<Operation>();
            for (int i = 0; i < _operations.Count; i++)
            {
                if (_operations[i].CategoryId == categoryId)
                    result.Add(_operations[i]);
            }
            return result;
        }
    }
}
