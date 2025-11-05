using Bank_Lib.Data;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IOperationRepository _operationRepository;
        private readonly ICategoryRepository _categoryRepository;

        public AnalyticsService(IOperationRepository operationRepository, ICategoryRepository categoryRepository)
        {
            _operationRepository = operationRepository;
            _categoryRepository = categoryRepository;
        }

        public decimal GetBalanceDifference(DateTime startDate, DateTime endDate)
        {
            var operations = _operationRepository.GetByPeriod(startDate, endDate);
            var income = operations.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount);
            var expenses = operations.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount);
            return income - expenses;
        }

        public Dictionary<string, decimal> GetIncomeByCategory(DateTime startDate, DateTime endDate)
        {
            var operations = _operationRepository.GetByPeriod(startDate, endDate)
                .Where(o => o.Type == OperationType.Income);
            
            return operations.GroupBy(o => o.CategoryId)
                .ToDictionary(
                    g => _categoryRepository.GetById(g.Key)?.Name ?? "Неизвестно",
                    g => g.Sum(o => o.Amount)
                );
        }

        public Dictionary<string, decimal> GetExpensesByCategory(DateTime startDate, DateTime endDate)
        {
            var operations = _operationRepository.GetByPeriod(startDate, endDate)
                .Where(o => o.Type == OperationType.Expense);
            
            return operations.GroupBy(o => o.CategoryId)
                .ToDictionary(
                    g => _categoryRepository.GetById(g.Key)?.Name ?? "Неизвестно",
                    g => g.Sum(o => o.Amount)
                );
        }

        public AnalyticsResult GetFullAnalytics(DateTime startDate, DateTime endDate)
        {
            var operations = _operationRepository.GetByPeriod(startDate, endDate);
            var income = operations.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount);
            var expenses = operations.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount);
            
            return new AnalyticsResult
            {
                TotalIncome = income,
                TotalExpenses = expenses,
                BalanceDifference = income - expenses,
                IncomeByCategory = GetIncomeByCategory(startDate, endDate),
                ExpensesByCategory = GetExpensesByCategory(startDate, endDate)
            };
        }
    }
}