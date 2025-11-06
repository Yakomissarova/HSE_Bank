using System;
using Bank_Lib.Models;

namespace Bank_Lib.Factories
{
    public class ServiceFactory : IServiceFactory
    {
        // Создание счета
        public BankAccount CreateBankAccount(string name, decimal initialBalance = 0)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Название счета не может быть пустым.");
            }

            if (initialBalance < 0)
            {
                throw new ArgumentException("Начальный баланс не может быть отрицательным.");
            }

            return new BankAccount(name.Trim(), initialBalance);
        }

        // Создание категории
        public Category CreateCategory(OperationType type, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Название категории не может быть пустым.");
            }

            return new Category(type, name.Trim());
        }

        // Создание операции
        public Operation CreateOperation(OperationType type, decimal amount, BankAccount account, Category category, string description = null)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account), "Счет не может быть null.");
            }

            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Категория не может быть null.");
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Сумма операции должна быть положительной.");
            }

            if (type == OperationType.Expense && account.Balance < amount)
            {
                throw new InvalidOperationException("Недостаточно средств на счете для выполнения операции.");
            }

            return new Operation(type, amount, account, category, description?.Trim());
        }
    }
}