using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Facades
{
    public class OperationFacade
    {
        private readonly IOperationService _operationService;
        private readonly ICategoryService _categoryService;
        private readonly IAccountService _accountService;

        public OperationFacade(IOperationService operationService, ICategoryService categoryService, IAccountService accountService)
        {
            _operationService = operationService;
            _categoryService = categoryService;
            _accountService = accountService;
        }

        // БАЗОВЫЕ ОПЕРАЦИИ (для команд)
        public Operation CreateOperation(OperationType type, decimal amount, int accountId, int categoryId, string description = null)
            => _operationService.CreateOperation(type, amount, accountId, categoryId, description);

        public void UpdateOperation(int id, decimal newAmount, string newDescription, int newCategoryId)
            => _operationService.UpdateOperation(id, newAmount, newDescription, newCategoryId);

        public void DeleteOperation(int id)
            => _operationService.DeleteOperation(id);

        public Operation GetOperation(int id)
            => _operationService.GetOperation(id);

        public List<Operation> GetAllOperations()
            => _operationService.GetAllOperations();

        public List<Operation> GetOperationsByAccount(int accountId)
            => _operationService.GetOperationsByAccount(accountId);

        // БИЗНЕС-СЦЕНАРИИ
        public Operation AddSalary(int accountId, decimal amount, string period = "")
        {
            var salaryCategory = _categoryService.GetCategoriesByType(OperationType.Income)
                .FirstOrDefault(c => c.Name.Contains("Зарплата"))
                ?? _categoryService.CreateCategory(OperationType.Income, "Зарплата");

            var description = string.IsNullOrEmpty(period) ? "Зарплата" : $"Зарплата за {period}";
            return CreateOperation(OperationType.Income, amount, accountId, salaryCategory.Id, description);
        }
        
    }
}