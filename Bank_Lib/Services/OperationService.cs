using Bank_Lib.Data;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Bank_Lib.Services
{
    public class OperationService : IOperationService
    {
        private readonly IOperationRepository _operationRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ICategoryRepository _categoryRepository;

        public OperationService(IOperationRepository operationRepository, 
                              IAccountRepository accountRepository,
                              ICategoryRepository categoryRepository)
        {
            _operationRepository = operationRepository;
            _accountRepository = accountRepository;
            _categoryRepository = categoryRepository;
        }

        public Operation CreateOperation(OperationType type, decimal amount, int accountId, int categoryId, string description = null)
        {
            ValidateOperationParameters(amount, accountId, categoryId, type);

            var account = _accountRepository.GetById(accountId);
            if (account == null || !account.IsActive)
                throw new ArgumentException("Счет не найден или неактивен");

            var category = _categoryRepository.GetById(categoryId);
            if (category == null || !category.IsActive)
                throw new ArgumentException("Категория не найдена или неактивна");

            if (category.Type != type)
                throw new ArgumentException($"Тип категории '{category.Name}' не соответствует типу операции {type}");

            var operation = new Operation(type, amount, account, category, description);
            _operationRepository.Add(operation);

            // Обновляем баланс счета
            UpdateAccountBalance(account, type, amount);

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

            // Сохраняем старую сумму для корректировки баланса
            var oldAmount = operation.Amount;
            var oldCategoryId = operation.CategoryId;

            // Обновляем операцию
            operation.Amount = amount;
            operation.Description = description;
            operation.CategoryId = categoryId;
            operation.Category = category;
            
            _operationRepository.Update(operation);

            // Корректируем баланс счета, если изменилась сумма
            if (oldAmount != amount)
            {
                var account = _accountRepository.GetById(operation.BankAccountId);
                if (account != null)
                {
                    // Отменяем старую операцию и применяем новую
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

            // Восстанавливаем баланс счета (отменяем операцию)
            var account = _accountRepository.GetById(operation.BankAccountId);
            if (account != null)
            {
                account.Balance += operation.Type == OperationType.Income ? -operation.Amount : operation.Amount;
                _accountRepository.Update(account);
            }

            _operationRepository.Delete(id);
        }

        public Operation GetOperation(int id)
        {
            var operation = _operationRepository.GetById(id);
            if (operation == null)
                throw new ArgumentException("Операция не найдена");

            // Загружаем связанные данные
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
                throw new ArgumentException("Счет не найден");

            var operations = _operationRepository.GetByAccountId(accountId);
            return LoadRelatedData(operations);
        }

        public List<Operation> GetOperationsByPeriod(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
                throw new ArgumentException("Начальная дата не может быть больше конечной");

            var operations = _operationRepository.GetByPeriod(startDate, endDate);
            return LoadRelatedData(operations);
        }

        public List<Operation> GetOperationsByCategory(int categoryId)
        {
            var category = _categoryRepository.GetById(categoryId);
            if (category == null)
                throw new ArgumentException("Категория не найдена");

            var operations = _operationRepository.GetByCategory(categoryId);
            return LoadRelatedData(operations);
        }

        public List<Operation> GetRecentOperations(int count = 10)
        {
            var allOperations = _operationRepository.GetAll();
            var recentOperations = allOperations
                .OrderByDescending(o => o.Date)
                .Take(count)
                .ToList();

            return LoadRelatedData(recentOperations);
        }

        public decimal GetTotalIncome(DateTime? startDate = null, DateTime? endDate = null)
        {
            var operations = GetOperationsInPeriod(startDate, endDate);
            return operations
                .Where(o => o.Type == OperationType.Income)
                .Sum(o => o.Amount);
        }

        public decimal GetTotalExpenses(DateTime? startDate = null, DateTime? endDate = null)
        {
            var operations = GetOperationsInPeriod(startDate, endDate);
            return operations
                .Where(o => o.Type == OperationType.Expense)
                .Sum(o => o.Amount);
        }

        private void ValidateOperationParameters(decimal amount, int accountId, int categoryId, OperationType type)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма операции должна быть положительной");

            if (accountId <= 0)
                throw new ArgumentException("Неверный идентификатор счета");

            if (categoryId <= 0)
                throw new ArgumentException("Неверный идентификатор категории");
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

        private List<Operation> GetOperationsInPeriod(DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue && endDate.HasValue)
            {
                return _operationRepository.GetByPeriod(startDate.Value, endDate.Value);
            }
            else if (startDate.HasValue)
            {
                var allOperations = _operationRepository.GetAll();
                return allOperations.Where(o => o.Date >= startDate.Value).ToList();
            }
            else if (endDate.HasValue)
            {
                var allOperations = _operationRepository.GetAll();
                return allOperations.Where(o => o.Date <= endDate.Value).ToList();
            }
            else
            {
                return _operationRepository.GetAll();
            }
        }
    }
}