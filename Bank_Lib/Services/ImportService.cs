using Bank_Lib.Import.Strategies;
using Bank_Lib.Models;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Import
{
    public class ImportService : DataImporterBase, IImportService
    {
        private readonly IAccountService _accountService;
        private readonly ICategoryService _categoryService;
        private readonly IOperationService _operationService;

        private IDataParseStrategy _currentStrategy;

        public ImportService(
            IDataParseStrategy strategy,
            IAccountService accountService,
            ICategoryService categoryService,
            IOperationService operationService)
            : base(strategy)
        {
            _currentStrategy = strategy;
            _accountService = accountService;
            _categoryService = categoryService;
            _operationService = operationService;
        }

        public void SetFormat(string format)
        {
            _currentStrategy = format.ToLower() switch
            {
                "csv" => new CsvParseStrategy(),
                "json" => new JsonParseStrategy(),
                _ => throw new ArgumentException("Неподдерживаемый формат импорта")
            };
        }

        public void Import(string filePath)
        {
            // переопределяем стратегию перед вызовом шаблонного метода
            var field = typeof(DataImporterBase).GetField("_strategy", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(this, _currentStrategy);
            }


            base.Import(filePath);
        }

        protected override void SaveData(BankData data)
        {
            foreach (var acc in data.Accounts)
            {
                _accountService.CreateAccount(acc.Name, acc.Balance);
            }

            foreach (var cat in data.Categories)
            {
                _categoryService.CreateCategory(cat.Type, cat.Name);
            }

            foreach (var op in data.Operations)
            {
                _operationService.CreateOperation(op.Type, op.Amount, op.BankAccountId, op.CategoryId, op.Description);
            }
        }
    }
}
