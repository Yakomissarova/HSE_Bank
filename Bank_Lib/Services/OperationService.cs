using Bank_Lib.Data;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using Bank_Lib.Factories;
using Bank_Lib.Observers;

namespace Bank_Lib.Services
{
    public class OperationService : IOperationService, IObservable
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IServiceFactory _factory;
        private readonly List<IObserver> _observers = new();

        public OperationService(
            IOperationRepository operationRepository,
            IAccountRepository accountRepository,
            ICategoryRepository categoryRepository,
            IServiceFactory factory)
        {
            _operationRepository = operationRepository;
            _accountRepository = accountRepository;
            _categoryRepository = categoryRepository;
            _factory = factory;
        }
        
        // реализуем IObservable
        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);
        public void Notify(string message)
        {
            foreach (var obs in _observers)
                obs.Update(message);
        }

        public Operation CreateOperation(OperationType type, decimal amount, int accountId, int categoryId, string description = null)
        {
            ValidateOperationParameters(amount, accountId, categoryId, type);

            var account = _accountRepository.GetById(accountId)
                          ?? throw new ArgumentException("Счет не найден или неактивен");

            var category = _categoryRepository.GetById(categoryId)
                           ?? throw new ArgumentException("Категория не найдена или неактивна");

            if (category.Type != type)
                throw new ArgumentException($"Тип категории '{category.Name}' не соответствует типу операции {type}");

            var operation = _factory.CreateOperation(type, amount, account, category, description);
            _operationRepository.Add(operation);

            UpdateAccountBalance(account, type, amount);
            
            Notify($"Создана операция {type} ({amount:C}) для счёта '{account.Name}' ({category.Name})");

            return operation;
        }

        public void UpdateOperation(int id, decimal amount, string description, int categoryId)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма операции должна быть положительной");

            var operation = _operationRepository.GetById(id);
            if (operation == null)
                throw new ArgumentException("Операция не найдена");

            var category = _categoryRepository.GetById(categoryId);
            if (category == null)
                throw new ArgumentException("Категория не найдена");

            if (category.Type != operation.Type)
                throw new ArgumentException($"Тип категории не соответствует типу операции");

            // сохраняем старую сумму для корректировки баланса
            var oldAmount = operation.Amount;
            var oldCategoryId = operation.CategoryId;

            // обновляем операцию
            operation.Amount = amount;
            operation.Description = description;
            operation.CategoryId = categoryId;
            operation.Category = category;
            
            _operationRepository.Update(operation);

            // корректируем баланс счета, если изменилась сумма
            if (oldAmount != amount)
            {
                var account = _accountRepository.GetById(operation.BankAccountId);
                if (account != null)
                {
                    // отменяем старую операцию и применяем новую
                    var difference = amount - oldAmount;
                    account.Balance += operation.Type == OperationType.Income ? difference : -difference;
                    _accountRepository.Update(account);
                }
            }
        }

        public void DeleteOperation(int id)
        {
            var operation = _operationRepository.GetById(id);
            if (operation == null) 
                return;

            // восстанавливаем баланс счета (отменяем операцию)
            var account = _accountRepository.GetById(operation.BankAccountId);
            if (account != null)
            {
                account.Balance += operation.Type == OperationType.Income ? -operation.Amount : operation.Amount;
                _accountRepository.Update(account);
            }

            _operationRepository.Delete(id);
            
            Notify($"Удалена операция #{id} ({operation.Type}, {operation.Amount:C}) со счёта '{account?.Name}'");

        }

        public Operation GetOperation(int id)
        {
            var operation = _operationRepository.GetById(id);
            if (operation == null)
                throw new ArgumentException("Операция не найдена");

            operation.BankAccount = _accountRepository.GetById(operation.BankAccountId);
            operation.Category = _categoryRepository.GetById(operation.CategoryId);

            return operation;
        }

        public List<Operation> GetAllOperations()
        {
            var operations = _operationRepository.GetAll();
            return LoadRelatedData(operations);
        }

        public List<Operation> GetOperationsByAccount(int accountId)
        {
            var account = _accountRepository.GetById(accountId);
            if (account == null)
            {
                throw new ArgumentException("Счет не найден");
            }

            var operations = _operationRepository.GetByAccountId(accountId);
            return LoadRelatedData(operations);
        }

        public List<Operation> GetOperationsByPeriod(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException("Начальная дата не может быть больше конечной");
            }

            var operations = _operationRepository.GetByPeriod(startDate, endDate);
            return LoadRelatedData(operations);
        }
        

        private void ValidateOperationParameters(decimal amount, int accountId, int categoryId, OperationType type)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма операции должна быть положительной");
            }

            if (accountId <= 0)
            {
                throw new ArgumentException("Неверный идентификатор счета");
            }

            if (categoryId <= 0)
            {
                throw new ArgumentException("Неверный идентификатор категории");
            }
        }

        private void UpdateAccountBalance(BankAccount account, OperationType type, decimal amount)
        {
            account.Balance += type == OperationType.Income ? amount : -amount;
            _accountRepository.Update(account);
        }

        private List<Operation> LoadRelatedData(List<Operation> operations)
        {
            foreach (var operation in operations)
            {
                operation.BankAccount = _accountRepository.GetById(operation.BankAccountId);
                operation.Category = _categoryRepository.GetById(operation.CategoryId);
            }
            return operations;
        }
    }
}