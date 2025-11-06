using Bank_Lib.Models;

namespace Bank_Lib.Import.Strategies
{
    public class CsvParseStrategy : IDataParseStrategy
    {
        public BankData Parse(string fileContent)
        {
            var data = new BankData();
            var lines = fileContent.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (parts.Length < 2) continue;

                switch (parts[0])
                {
                    case "Account":
                        data.Accounts.Add(new BankAccount
                        {
                            Id = int.Parse(parts[1]),
                            Name = parts[2],
                            Balance = decimal.Parse(parts[3]),
                            IsActive = bool.Parse(parts[4])
                        });
                        break;

                    case "Category":
                        data.Categories.Add(new Category
                        {
                            Id = int.Parse(parts[1]),
                            Name = parts[2],
                            Type = Enum.Parse<OperationType>(parts[3]),
                            IsActive = bool.Parse(parts[4])
                        });
                        break;

                    case "Operation":
                        data.Operations.Add(new Operation
                        {
                            Id = int.Parse(parts[1]),
                            Type = Enum.Parse<OperationType>(parts[2]),
                            BankAccountId = int.Parse(parts[3]),
                            CategoryId = int.Parse(parts[4]),
                            Amount = decimal.Parse(parts[5]),
                            Description = parts[6],
                            Date = DateTime.Parse(parts[7])
                        });
                        break;
                }
            }

            return data;
        }
    }
}
