using Bank_Lib.Export;
using Bank_Lib.Services.Interfaces;

namespace Bank_Lib.Services
{
    public class ExportService : IExportService
    {
        private readonly IAccountService _accountService;
        private readonly ICategoryService _categoryService;
        private readonly IOperationService _operationService;

        public ExportService(IAccountService acc, ICategoryService cat, IOperationService op)
        {
            _accountService = acc;
            _categoryService = cat;
            _operationService = op;
        }

        public void ExportAll(string format, string path)
        {
            IDataVisitor visitor = format.ToLower() switch
            {
                "csv"  => new CsvExportVisitor(),
                "json" => new JsonExportVisitor(),
                "txt"  => new TxtExportVisitor(),
                _ => throw new ArgumentException("Неподдерживаемый формат")
            };

            foreach (var acc in _accountService.GetAllAccounts())
            {
                visitor.Visit(acc);
            }

            foreach (var cat in _categoryService.GetAllCategories())
            {
                visitor.Visit(cat);
            }

            foreach (var op in _operationService.GetAllOperations())
            {
                visitor.Visit(op);
            }

            visitor.SaveToFile(path);
        }
    }
}