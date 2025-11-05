using Bank_Lib.Models;
using System.Text;
using System.Xml.Linq;

namespace Bank_Lib.Export
{
    public class XmlExportVisitor : IDataVisitor
    {
        private readonly XDocument _document;
        private XElement _currentElement;

        public XmlExportVisitor()
        {
            _document = new XDocument(new XElement("FinancialData"));
            _currentElement = _document.Root;
        }

        public void Visit(BankAccount account)
        {
            var accountElement = new XElement("Account",
                new XElement("Id", account.Id),
                new XElement("Name", account.Name),
                new XElement("Balance", account.Balance)
            );
            _currentElement.Add(accountElement);
        }

        public void Visit(Operation operation)
        {
            var operationElement = new XElement("Operation",
                new XElement("Id", operation.Id),
                new XElement("Type", operation.Type),
                new XElement("Amount", operation.Amount),
                new XElement("Date", operation.Date),
                new XElement("Description", operation.Description ?? ""),
                new XElement("AccountId", operation.BankAccountId),
                new XElement("CategoryId", operation.CategoryId)
            );
            _currentElement.Add(operationElement);
        }

        public void Visit(Category category)
        {
            var categoryElement = new XElement("Category",
                new XElement("Id", category.Id),
                new XElement("Type", category.Type),
                new XElement("Name", category.Name)
            );
            _currentElement.Add(categoryElement);
        }

        public string GetResult() => _document.ToString();
    }
}