using HSE_Bank_Console.MenuService;

namespace HSE_Bank_Console.Menus
{
    public class MainMenu : MenuBase
    {
        private readonly IMenuService _menuService;
        private readonly AccountMenu _accountMenu;
        private readonly CategoryMenu _categoryMenu;
        private readonly OperationMenu _operationMenu;
        private readonly CommandHistoryMenu _historyMenu;
        private readonly ImportMenu _importMenu;
        private readonly ExportMenu _exportMenu;

        public override string Title => "Главное меню";

        public MainMenu(
            IMenuService menuService,
            AccountMenu accountMenu,
            CategoryMenu categoryMenu,
            OperationMenu operationMenu,
            CommandHistoryMenu historyMenu,
            ImportMenu importMenu,
            ExportMenu exportMenu)
        {
            _menuService = menuService;
            _accountMenu = accountMenu;
            _categoryMenu = categoryMenu;
            _operationMenu = operationMenu;
            _historyMenu = historyMenu;
            _importMenu = importMenu;
            _exportMenu = exportMenu;

            Build();
        }

        private void Build()
        {
            Add("Работа со счетами", () => _menuService.Show(_accountMenu));
            Add("Работа с категориями", () => _menuService.Show(_categoryMenu));
            Add("Работа с операциями", () => _menuService.Show(_operationMenu));
            Add("История команд", () => _menuService.Show(_historyMenu));
            Add("Импорт данных", () => _menuService.Show(_importMenu));
            Add("Экспорт данных", () => _menuService.Show(_exportMenu));
            Add("Выход", Exit);
        }

        private void Exit()
        {
            Console.Clear();
            Console.WriteLine("Выход из приложения...");
            Environment.Exit(0);
        }
    }
}
