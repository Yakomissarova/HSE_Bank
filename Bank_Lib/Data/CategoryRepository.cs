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
            Category existing = null;
            for (int i = 0; i < _categories.Count; i++)
            {
                if (_categories[i].Id == category.Id)
                {
                    existing = _categories[i];
                    break;
                }
            }

            if (existing != null)
            {
                existing.Name = category.Name;
                existing.Type = category.Type;
                existing.IsActive = category.IsActive;
            }
        }

        public void Delete(int id)
        {
            Category categoryToRemove = null;
            for (int i = 0; i < _categories.Count; i++)
            {
                if (_categories[i].Id == id)
                {
                    categoryToRemove = _categories[i];
                    break;
                }
            }

            if (categoryToRemove != null)
                _categories.Remove(categoryToRemove);
        }

        public Category GetById(int id)
        {
            for (int i = 0; i < _categories.Count; i++)
            {
                if (_categories[i].Id == id)
                    return _categories[i];
            }
            return null;
        }

        public List<Category> GetActiveCategories()
        {
            var result = new List<Category>();
            for (int i = 0; i < _categories.Count; i++)
            {
                if (_categories[i].IsActive)
                    result.Add(_categories[i]);
            }
            return result;
        }

        public List<Category> GetAll()
        {
            return new List<Category>(_categories);
        }

        public List<Category> GetByType(OperationType type)
        {
            var result = new List<Category>();
            for (int i = 0; i < _categories.Count; i++)
            {
                if (_categories[i].Type == type)
                    result.Add(_categories[i]);
            }
            return result;
        }
    }
}
