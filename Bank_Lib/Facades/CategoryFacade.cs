using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Facades
{
    public class CategoryFacade
    {
        private readonly ICategoryService _categoryService;

        public CategoryFacade(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // БАЗОВЫЕ ОПЕРАЦИИ (для команд)
        public Category CreateCategory(OperationType type, string name)
            => _categoryService.CreateCategory(type, name);

        public void UpdateCategory(int id, string newName)
            => _categoryService.UpdateCategory(id, newName);

        public void DeleteCategory(int id)
            => _categoryService.DeleteCategory(id);

        public Category GetCategory(int id)
            => _categoryService.GetCategory(id);

        public List<Category> GetAllCategories()
            => _categoryService.GetAllCategories();

        public List<Category> GetCategoriesByType(OperationType type)
            => _categoryService.GetCategoriesByType(type);

        // БИЗНЕС-СЦЕНАРИИ
        public Category GetOrCreateCategory(string name, OperationType type)
        {
            return GetCategoriesByType(type)
                       .FirstOrDefault(c => c.Name == name)
                   ?? CreateCategory(type, name);
        }
    }
}