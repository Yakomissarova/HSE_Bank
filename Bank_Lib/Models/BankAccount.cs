namespace Bank_Lib.Models
{
    // Счет
    public class BankAccount
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; } = true;

        public BankAccount() { }

        public BankAccount(string name, decimal initialBalance = 0)
        {
            Name = name;
            Balance = initialBalance;
        }
    }
}