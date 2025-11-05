using Bank_Lib.Models;
using System.Collections.Generic;

namespace Bank_Lib.Services.Interfaces
{
    public interface ICategoryService
    {
        Category CreateCategory(OperationType type, string name);
        void UpdateCategory(int id, string name);
        void DeleteCategory(int id);
        Category GetCategory(int id);
        List<Category> GetAllCategories();
        List<Category> GetCategoriesByType(OperationType type);
    }
}