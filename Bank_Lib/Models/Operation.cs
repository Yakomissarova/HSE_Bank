using System;

namespace Bank_Lib.Models
{
    // Операция
    public class Operation
    {
        public int Id { get; set; }
        public OperationType Type { get; set; }
        public int BankAccountId { get; set; }
        public BankAccount BankAccount { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public Operation() { }

        public Operation(OperationType type, decimal amount, BankAccount account, Category category, string description = null)
        {
            Type = type;
            Amount = amount;
            BankAccount = account;
            BankAccountId = account.Id;
            Category = category;
            CategoryId = category.Id;
            Date = DateTime.Now;
            Description = description;
        }
    }
}