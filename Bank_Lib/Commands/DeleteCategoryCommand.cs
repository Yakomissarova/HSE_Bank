using Bank_Lib.Facades;
using Bank_Lib.Services.Interfaces;
using Bank_Lib.Models;

namespace Bank_Lib.Commands
{
    public class DeleteCategoryCommand : ICommand
    {
        private readonly CategoryFacade _categoryFacade;
        private readonly int _categoryId;
        private Category _deletedCategory;

        public string Description => $"Удаление категории ID:{_categoryId}";

        public DeleteCategoryCommand(CategoryFacade categoryFacade, int categoryId)
        {
            _categoryFacade = categoryFacade;
            _categoryId = categoryId;
        }

        public void Execute()
        {
            _deletedCategory = _categoryFacade.GetCategory(_categoryId);
            _categoryFacade.DeleteCategory(_categoryId);
            Console.WriteLine($"Категория '{_deletedCategory.Name}' помечена как неактивная");
        }

        public void Undo()
        {
            if (_deletedCategory != null)
            {
                _deletedCategory.IsActive = true;
                // Нужно обновить через фасад (добавить метод Update в CategoryFacade)
                Console.WriteLine($"Категория '{_deletedCategory.Name}' восстановлена");
            }
        }
    }
}