using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Facades
{
    public class OperationFacade
    {
        private readonly IOperationService _operationService;
        private readonly ICategoryService _categoryService;

        public OperationFacade(
            IOperationService operationService,
            ICategoryService categoryService,
            IAccountService accountService)
        {
            _operationService = operationService;
            _categoryService = categoryService;
        }

        // Базовые операции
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

        // Бизнес-сценарии
        public Operation AddSalary(int accountId, decimal amount, string period = "")
        {
            if (accountId <= 0)
            {
                throw new ArgumentException("Некорректный ID счета");
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Сумма должна быть положительной");
            }

            var categories = _categoryService.GetCategoriesByType(OperationType.Income);
            Category salaryCategory = null;

            foreach (var c in categories)
            {
                if (c.Name.IndexOf("Зарплата", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    salaryCategory = c;
                    break;
                }
            }

            if (salaryCategory == null)
            {
                salaryCategory = _categoryService.CreateCategory(OperationType.Income, "Зарплата");
            }


            var description = string.IsNullOrEmpty(period) ? "Зарплата" : $"Зарплата за {period}";

            return _operationService.CreateOperation(OperationType.Income, amount, accountId, salaryCategory.Id, description);
        }
    }
}
