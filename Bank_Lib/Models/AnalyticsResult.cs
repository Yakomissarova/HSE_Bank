using System.Collections.Generic;

namespace Bank_Lib.Models
{
    public class AnalyticsResult
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal BalanceDifference { get; set; }
        public Dictionary<string, decimal> IncomeByCategory { get; set; }
        public Dictionary<string, decimal> ExpensesByCategory { get; set; }

        public AnalyticsResult()
        {
            IncomeByCategory = new Dictionary<string, decimal>();
            ExpensesByCategory = new Dictionary<string, decimal>();
        }
    }
}