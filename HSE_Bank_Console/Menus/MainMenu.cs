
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

        public override string Title => "HSE БАНК - Главное меню";

        public MainMenu(
            IMenuService menuService,
            AccountMenu accountMenu,
            CategoryMenu categoryMenu,
            OperationMenu operationMenu,
            CommandHistoryMenu historyMenu)
        {
            _menuService = menuService;
            _accountMenu = accountMenu;
            _categoryMenu = categoryMenu;
            _operationMenu = operationMenu;
            _historyMenu = historyMenu;

            Build();
        }

        private void Build()
        {
            Add("Работа со счетами", () => _menuService.NavigateTo(_accountMenu));
            Add("Работа с категориями", () => _menuService.NavigateTo(_categoryMenu));
            Add("Работа с операциями", () => _menuService.NavigateTo(_operationMenu));
            Add("История команд", () => _menuService.NavigateTo(_historyMenu));
            Add("Выход", () => Environment.Exit(0));
        }

        protected override void OnEscape()
        {
            Environment.Exit(0);
        }
    }
}
