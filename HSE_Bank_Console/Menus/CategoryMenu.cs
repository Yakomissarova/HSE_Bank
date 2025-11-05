using Bank_Lib.Commands;
using Bank_Lib.Facades;
using Bank_Lib.Models;
using HSE_Bank_Console.MenuService;
using HSE_Bank_Console.Helpers;

namespace HSE_Bank_Console.Menus
{
    public class CategoryMenu : MenuBase
    {
        private readonly IMenuService _menuService;
        private readonly CategoryFacade _facade;
        private readonly CommandInvoker _invoker;

        public override string Title => "Демонстрация CategoryFacade";

        public CategoryMenu(IMenuService menuService, CategoryFacade facade, CommandInvoker invoker)
        {
            _menuService = menuService;
            _facade = facade;
            _invoker = invoker;

            Build();
        }

        private void Build()
        {
            Add("Создать категорию дохода", () => Create(OperationType.Income));
            Add("Создать категорию расхода", () => Create(OperationType.Expense));
            Add("Показать все категории", ShowAll);
            Add("Редактировать категорию", Edit);
            Add("Удалить категорию", Delete);
            Add("Назад", () => _menuService.GoBack());
        }

        private void Create(OperationType type)
        {
            Console.Clear();
            var name = ConsoleHelper.ReadNonEmptyString($"Введите название категории ({type}): ");
            var cmd = new CreateCategoryCommand(_facade, type, name);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void ShowAll()
        {
            Console.Clear();
            var cats = _facade.GetAllCategories();
            Console.WriteLine("=== Категории ===");
            foreach (var c in cats)
                Console.WriteLine($"{c.Id}. {c.Name} - {c.Type} {(c.IsActive ? "" : "[НЕАКТИВНА]")}");
            ConsoleHelper.Pause();
        }

        private void Edit()
        {
            Console.Clear();
            ShowAll();
            var id = ConsoleHelper.ReadInt("Введите ID категории для редактирования: ");
            var newName = ConsoleHelper.ReadNonEmptyString("Введите новое название: ");
            var cmd = new EditCategoryCommand(_facade, id, newName);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void Delete()
        {
            Console.Clear();
            ShowAll();
            var id = ConsoleHelper.ReadInt("Введите ID категории для удаления: ");
            var cmd = new DeleteCategoryCommand(_facade, id);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }
    }
}
