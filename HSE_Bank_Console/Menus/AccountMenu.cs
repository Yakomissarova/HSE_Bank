using Bank_Lib.Commands;
using Bank_Lib.Facades;
using HSE_Bank_Console.MenuService;
using HSE_Bank_Console.Helpers;

namespace HSE_Bank_Console.Menus
{
    public class AccountMenu : MenuBase
    {
        private readonly IMenuService _menuService;
        private readonly AccountFacade _facade;
        private readonly CommandInvoker _invoker;

        public override string Title => "Демонстрация AccountFacade";

        public AccountMenu(IMenuService menuService, AccountFacade facade, CommandInvoker invoker)
        {
            _menuService = menuService;
            _facade = facade;
            _invoker = invoker;

            Build();
        }

        private void Build()
        {
            Add("Создать обычный счет", CreateRegularAccount);
            Add("Создать накопительный счет", CreateSavingsAccount);
            Add("Показать все счета", ShowAllAccounts);
            Add("Редактировать счет", EditAccount);
            Add("Удалить счет", DeleteAccount);
            Add("Перевод между счетами", TransferBetweenAccounts);
            Add("Общий баланс", ShowTotalBalance);
            Add("Назад", () => _menuService.GoBack());
        }

        private void CreateRegularAccount()
        {
            Console.Clear();
            var name = ConsoleHelper.ReadNonEmptyString("Введите название счета: ");
            var balance = ConsoleHelper.ReadDecimal("Введите начальный баланс: ");
            var cmd = new CreateAccountCommand(_facade, name, balance);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void CreateSavingsAccount()
        {
            Console.Clear();
            var name = ConsoleHelper.ReadNonEmptyString("Введите название накопительного счета: ");
            var deposit = ConsoleHelper.ReadDecimal("Введите начальный взнос (мин. 1000): ");
            if (deposit < 1000m)
            {
                ConsoleHelper.WriteError("Минимальный взнос для накопительного счета — 1000.");
                ConsoleHelper.Pause();
                return;
            }
            var cmd = new CreateSavingsAccountCommand(_facade, name, deposit);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void ShowAllAccounts()
        {
            Console.Clear();
            var accounts = _facade.GetAllAccounts();
            Console.WriteLine("=== Список счетов ===");
            foreach (var a in accounts)
            {
                Console.WriteLine($"{a.Id}. {a.Name} - {a.Balance:C} {(a.IsActive ? "" : "[НЕАКТИВЕН]")}");
            }
            ConsoleHelper.Pause();
        }

        private void EditAccount()
        {
            Console.Clear();
            ShowAllAccounts();
            var id = ConsoleHelper.ReadInt("Введите ID счета для редактирования: ");
            var account = _facade.GetAccount(id);
            if (account == null)
            {
                ConsoleHelper.WriteError($"Счет с ID {id} не найден.");
                ConsoleHelper.Pause();
                return;
            }
            var newName = ConsoleHelper.ReadNonEmptyString("Введите новое название: ");
            var cmd = new EditAccountCommand(_facade, id, newName);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void DeleteAccount()
        {
            Console.Clear();
            ShowAllAccounts();
            var id = ConsoleHelper.ReadInt("Введите ID счета для удаления: ");
            var cmd = new DeleteAccountCommand(_facade, id);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void TransferBetweenAccounts()
        {
            Console.Clear();
            ShowAllAccounts();
            var fromId = ConsoleHelper.ReadInt("Введите ID счета отправителя: ");
            var toId = ConsoleHelper.ReadInt("Введите ID счета получателя: ");
            if (fromId == toId)
            {
                ConsoleHelper.WriteError("Счёт отправителя и получателя не могут совпадать.");
                ConsoleHelper.Pause();
                return;
            }
            var amount = ConsoleHelper.ReadDecimal("Введите сумму перевода: ");
            var desc = ConsoleHelper.ReadNonEmptyString("Введите описание перевода: ");
            var cmd = new TransferBetweenAccountsCommand(_facade, fromId, toId, amount, desc);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void ShowTotalBalance()
        {
            Console.Clear();
            var total = _facade.GetTotalBalance();
            Console.WriteLine($"Общий баланс всех счетов: {total:C}");
            ConsoleHelper.Pause();
        }
    }
}
