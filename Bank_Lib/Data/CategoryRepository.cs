using Bank_Lib.Models;

namespace Bank_Lib.Data
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories = new();
        private int _nextId = 1;

        public void Add(Category category)
        {
            category.Id = _nextId++;
            _categories.Add(category);
        }

        public void Update(Category category)
        {
            var existing = _categories.FirstOrDefault(c => c.Id == category.Id);
            if (existing != null)
            {
                existing.Name = category.Name;
                existing.Type = category.Type;
                existing.IsActive = category.IsActive;
            }
        }

        public void Delete(int id)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            if (category != null)
                _categories.Remove(category);
        }

        public Category GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

        public List<Category> GetActiveCategories() => _categories.Where(a => a.IsActive).ToList();
        
        public List<Category> GetAll() => new (_categories);
        
        public List<Category> GetByType(OperationType type) => 
            _categories.Where(c => c.Type == type).ToList();
    }
}