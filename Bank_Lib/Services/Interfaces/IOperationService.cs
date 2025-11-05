using Bank_Lib.Models;
using System.Collections.Generic;

namespace Bank_Lib.Services.Interfaces
{
    public interface IOperationService
    {
        Operation CreateOperation(OperationType type, decimal amount, int accountId, int categoryId, string description = null);
        void UpdateOperation(int id, decimal amount, string description, int categoryId);
        void DeleteOperation(int id);
        Operation GetOperation(int id);
        List<Operation> GetAllOperations();
        List<Operation> GetOperationsByAccount(int accountId);
        List<Operation> GetOperationsByPeriod(System.DateTime startDate, System.DateTime endDate);
    }
}