using Bank_Lib.Models;

namespace Bank_Lib.Data
{
    public interface ICategoryRepository
    {
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
        Category GetById(int id);
        List<Category> GetActiveCategories();
        List<Category> GetAll();
        List<Category> GetByType(OperationType type);
    }
}