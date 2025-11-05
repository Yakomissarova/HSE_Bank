using Bank_Lib.Models;
using System;
using System.Collections.Generic;

namespace Bank_Lib.Services.Interfaces
{
    public interface IAnalyticsService
    {
        decimal GetBalanceDifference(DateTime startDate, DateTime endDate);
        Dictionary<string, decimal> GetIncomeByCategory(DateTime startDate, DateTime endDate);
        Dictionary<string, decimal> GetExpensesByCategory(DateTime startDate, DateTime endDate);
        AnalyticsResult GetFullAnalytics(DateTime startDate, DateTime endDate);
    }
}