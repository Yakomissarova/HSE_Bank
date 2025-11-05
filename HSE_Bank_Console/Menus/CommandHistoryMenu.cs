using HSE_Bank_Console.MenuService;
using HSE_Bank_Console.Helpers;
using Bank_Lib.Commands;

namespace HSE_Bank_Console.Menus
{
    public class CommandHistoryMenu : MenuBase
    {
        private readonly IMenuService _menuService;
        private readonly CommandInvoker _invoker;

        public override string Title => "История команд";

        public CommandHistoryMenu(IMenuService menuService, CommandInvoker invoker)
        {
            _menuService = menuService;
            _invoker = invoker;

            Build();
        }

        private void Build()
        {
            Add("Показать историю команд", ShowHistory);
            Add("Отменить последнюю команду (Undo)", () => { _invoker.Undo(); ConsoleHelper.Pause(); });
            Add("Назад", () => _menuService.GoBack());
        }

        private void ShowHistory()
        {
            Console.Clear();
            Console.WriteLine("=== История команд ===");
            _invoker.ShowHistory();
            ConsoleHelper.Pause();
        }
    }
}