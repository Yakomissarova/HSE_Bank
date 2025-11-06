namespace Bank_Lib.Models
{
    // Категория
    public class Category
    {
        public int Id { get; set; }
        public OperationType Type { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; } = true;

        public Category() { }

        public Category(OperationType type, string name)
        {
            Type = type;
            Name = name;
        }
    }
}