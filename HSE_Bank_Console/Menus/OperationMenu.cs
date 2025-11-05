using Bank_Lib.Commands;
using Bank_Lib.Facades;
using Bank_Lib.Models;
using HSE_Bank_Console.MenuService;
using HSE_Bank_Console.Helpers;
using System;
using System.Linq;

namespace HSE_Bank_Console.Menus
{
    public class OperationMenu : MenuBase
    {
        private readonly IMenuService _menuService;
        private readonly OperationFacade _operationFacade;
        private readonly AccountFacade _accountFacade;
        private readonly CategoryFacade _categoryFacade;
        private readonly CommandInvoker _invoker;

        public override string Title => "Демонстрация OperationFacade";

        public OperationMenu(
            IMenuService menuService,
            OperationFacade operationFacade,
            AccountFacade accountFacade,
            CategoryFacade categoryFacade,
            CommandInvoker invoker)
        {
            _menuService = menuService;
            _operationFacade = operationFacade;
            _accountFacade = accountFacade;
            _categoryFacade = categoryFacade;
            _invoker = invoker;

            Build();
        }

        private void Build()
        {
            Add("Добавить операцию дохода", () => AddOperation(OperationType.Income));
            Add("Добавить операцию расхода", () => AddOperation(OperationType.Expense));
            Add("Начислить зарплату", AddSalary);
            Add("Показать все операции", ShowAll);
            Add("Редактировать операцию", EditOperation);
            Add("Удалить операцию", DeleteOperation);
            Add("Назад", () => _menuService.GoBack());
        }

        private void AddOperation(OperationType type)
        {
            Console.Clear();
            Console.WriteLine($"=== Добавление операции ({type}) ===");

            var accounts = _accountFacade.GetAllAccounts().ToList();
            if (!accounts.Any())
            {
                ConsoleHelper.WriteError("Нет доступных счетов. Создайте счёт сначала.");
                ConsoleHelper.Pause();
                return;
            }

            foreach (var a in accounts) Console.WriteLine($"{a.Id}. {a.Name} — {a.Balance:C}");
            var accountId = ConsoleHelper.ReadInt("Введите ID счета: ");

            var categories = _categoryFacade.GetCategoriesByType(type).ToList();
            if (!categories.Any())
            {
                ConsoleHelper.WriteError($"Нет категорий типа {type}. Создайте категорию сначала.");
                ConsoleHelper.Pause();
                return;
            }

            foreach (var c in categories) Console.WriteLine($"{c.Id}. {c.Name}");
            var categoryId = ConsoleHelper.ReadInt("Введите ID категории: ");

            var amount = ConsoleHelper.ReadDecimal("Введите сумму: ");
            var description = ConsoleHelper.ReadNonEmptyString("Введите описание: ");

            var cmd = new AddOperationCommand(_operationFacade, type, amount, accountId, categoryId, description);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void AddSalary()
        {
            Console.Clear();
            Console.WriteLine("=== Начисление зарплаты ===");
            var accounts = _accountFacade.GetAllAccounts().ToList();
            if (!accounts.Any())
            {
                ConsoleHelper.WriteError("Нет доступных счетов.");
                ConsoleHelper.Pause();
                return;
            }

            foreach (var a in accounts) Console.WriteLine($"{a.Id}. {a.Name} — {a.Balance:C}");
            var accountId = ConsoleHelper.ReadInt("Введите ID счета для начисления зарплаты: ");
            var amount = ConsoleHelper.ReadDecimal("Введите сумму зарплаты: ");
            var period = ConsoleHelper.ReadNonEmptyString("Введите период (например, 'за ноябрь'): ");

            var cmd = new AddSalaryCommand(_operationFacade, accountId, amount, period);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void ShowAll()
        {
            Console.Clear();
            var ops = _operationFacade.GetAllOperations().ToList();
            if (!ops.Any())
            {
                Console.WriteLine("Операции отсутствуют.");
            }
            else
            {
                Console.WriteLine("=== Список операций ===");
                foreach (var op in ops)
                {
                    Console.WriteLine($"{op.Id}. {op.Date:dd.MM.yyyy} - {op.Type} - {op.Amount:C}");
                    Console.WriteLine($"   Описание: {op.Description}");
                }
            }
            ConsoleHelper.Pause();
        }

        private void EditOperation()
        {
            Console.Clear();
            ShowAll();
            var id = ConsoleHelper.ReadInt("Введите ID операции для редактирования: ");
            var op = _operationFacade.GetOperation(id);
            if (op == null)
            {
                ConsoleHelper.WriteError("Операция не найдена.");
                ConsoleHelper.Pause();
                return;
            }

            var newAmount = ConsoleHelper.ReadDecimal($"Введите новую сумму (текущая {op.Amount}): ");
            var newDescription = ConsoleHelper.ReadNonEmptyString($"Введите новое описание (текущее '{op.Description}'): ");

            var cmd = new EditOperationCommand(_operationFacade, id, newAmount, newDescription, op.CategoryId);
            _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
            ConsoleHelper.Pause();
        }

        private void DeleteOperation()
        {
            Console.Clear();
            ShowAll();
            var id = ConsoleHelper.ReadInt("Введите ID операции для удаления: ");
            var op = _operationFacade.GetOperation(id);
            if (op == null)
            {
                ConsoleHelper.WriteError("Операция не найдена.");
                ConsoleHelper.Pause();
                return;
            }

            Console.Write($"Подтвердите удаление операции #{op.Id} (Y/N): ");
            var k = Console.ReadKey(true).Key;
            if (k == ConsoleKey.Y)
            {
                var cmd = new DeleteOperationCommand(_operationFacade, id);
                _invoker.ExecuteCommand(new TimedCommandDecorator(cmd));
                ConsoleHelper.WriteInfo("Операция удалена.");
            }
            else
            {
                Console.WriteLine("Удаление отменено.");
            }
            ConsoleHelper.Pause();
        }
    }
}
