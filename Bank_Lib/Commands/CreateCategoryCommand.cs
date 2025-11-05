using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;
using System;
using Bank_Lib.Facades;

namespace Bank_Lib.Commands
{
    public class CreateCategoryCommand : ICommand
    {
        private readonly CategoryFacade _categoryFacade;
        private readonly OperationType _type;
        private readonly string _name;
        private Category _createdCategory;

        public string Description => $"Создание категории '{_name}' ({_type})";

        public CreateCategoryCommand(CategoryFacade categoryFacade, OperationType type, string name)
        {
            _categoryFacade = categoryFacade;
            _type = type;
            _name = name;
        }

        public void Execute()
        {
            _createdCategory = _categoryFacade.CreateCategory(_type, _name);
            Console.WriteLine($"Категория создана: {_createdCategory.Name} ({_createdCategory.Type})");
        }

        public void Undo()
        {
            if (_createdCategory != null)
            {
                _categoryFacade.DeleteCategory(_createdCategory.Id);
                Console.WriteLine($"Категория '{_createdCategory.Name}' удалена");
                _createdCategory = null;
            }
        }
    }
}