using Bank_Lib.Facades;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Commands
{
    public class EditCategoryCommand : ICommand
    {
        private readonly CategoryFacade _categoryFacade;
        private readonly int _categoryId;
        private readonly string _newName;
        private string _oldName;

        public string Description => $"Редактирование категории ID:{_categoryId}";

        public EditCategoryCommand(CategoryFacade categoryFacade, int categoryId, string newName)
        {
            _categoryFacade = categoryFacade;
            _categoryId = categoryId;
            _newName = newName;
        }

        public void Execute()
        {
            var category = _categoryFacade.GetCategory(_categoryId);
            _oldName = category.Name;
            _categoryFacade.UpdateCategory(_categoryId, _newName);
            Console.WriteLine($"Категория обновлена: '{_oldName}' -> '{_newName}'");
        }

        public void Undo()
        {
            if (_oldName != null)
            {
                _categoryFacade.UpdateCategory(_categoryId, _oldName);
                Console.WriteLine($"Восстановлено имя категории: '{_newName}' -> '{_oldName}'");
            }
        }
    }
}