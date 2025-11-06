namespace Bank_Lib.Models
{
    // Модель для импорта/экстпорта данных
    public class BankData
    {
        public List<BankAccount> Accounts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Operation> Operations { get; set; } = new();
    }
}