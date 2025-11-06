using Bank_Lib.Data;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using Bank_Lib.Factories;

namespace Bank_Lib.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IOperationRepository _operationRepository;
        private readonly IServiceFactory _factory;

        public CategoryService(
            ICategoryRepository categoryRepository,
            IOperationRepository operationRepository,
            IServiceFactory factory)
        {
            _categoryRepository = categoryRepository;
            _operationRepository = operationRepository;
            _factory = factory;
        }

        public Category CreateCategory(OperationType type, string name)
        {
            var category = _factory.CreateCategory(type, name);
            _categoryRepository.Add(category);
            return category;
        }

        public void UpdateCategory(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название категории не может быть пустым");

            var category = _categoryRepository.GetById(id);
            if (category == null)
                throw new ArgumentException("Категория не найдена");

            var existingCategories = _categoryRepository.GetByType(category.Type);
            if (existingCategories.Any(c => c.Id != id && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Категория с именем '{name}' уже существует для типа {category.Type}");

            category.Name = name;
            _categoryRepository.Update(category);
        }

        public void DeleteCategory(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null) return;

            category.IsActive = false;
            _categoryRepository.Update(category);
        }

        public Category GetCategory(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
                throw new ArgumentException("Категория не найдена");

            return category;
        }

        public List<Category> GetAllCategories() =>
            _categoryRepository.GetAll().Where(c => c.IsActive).ToList();

        public List<Category> GetCategoriesByType(OperationType type) =>
            _categoryRepository.GetByType(type).Where(c => c.IsActive).ToList();
    }
}
