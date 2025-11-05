using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using System.Linq;

namespace Bank_Lib.Facades
{
    public class AnalyticsFacade
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly IOperationService _operationService;

        public AnalyticsFacade(IAnalyticsService analyticsService, IOperationService operationService)
        {
            _analyticsService = analyticsService;
            _operationService = operationService;
        }

        // ✅ ГОТОВЫЕ ОТЧЕТЫ вместо сырых данных
        public string GetMonthlyReport(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var analytics = _analyticsService.GetFullAnalytics(startDate, endDate);
            var savingsRate = analytics.TotalIncome > 0 
                ? (analytics.BalanceDifference / analytics.TotalIncome) * 100 
                : 0;

            return $"""
                Финансовый отчет за {startDate:MMMM yyyy}
                
                Доходы: {analytics.TotalIncome:C}
                Расходы: {analytics.TotalExpenses:C}
                Остаток: {analytics.BalanceDifference:C}
                Норма сбережений: {savingsRate:F1}%
                
                Топ категорий расходов:
                {string.Join("\n", analytics.ExpensesByCategory
                    .OrderByDescending(x => x.Value)
                    .Take(3)
                    .Select(x => $"  {x.Key}: {x.Value:C}"))}
                """;
        }

        public IEnumerable<string> GetSpendingAlerts(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var expenses = _analyticsService.GetExpensesByCategory(startDate, endDate);
            var alerts = new List<string>();

            foreach (var (category, amount) in expenses.OrderByDescending(x => x.Value))
            {
                if (amount > 10000)
                    alerts.Add($"Высокие расходы на {category}: {amount:C}");
                else if (amount > 5000)
                    alerts.Add($"Значительные расходы на {category}: {amount:C}");
            }

            return alerts;
        }

        public decimal GetAverageDailySpending(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            var daysInMonth = (endDate - startDate).Days + 1;

            var analytics = _analyticsService.GetFullAnalytics(startDate, endDate);
            return analytics.TotalExpenses / daysInMonth;
        }
    }
}