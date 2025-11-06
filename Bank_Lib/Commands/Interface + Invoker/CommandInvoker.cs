namespace Bank_Lib.Commands
{
    public class CommandInvoker
    {
        private readonly Stack<ICommand> _commandHistory = new();

        public void ExecuteCommand(ICommand command, bool measureTime = false)
        {
            ICommand commandToExecute = measureTime ? new TimedCommandDecorator(command) : command;

            commandToExecute.Execute();
            _commandHistory.Push(command);
        }

        public void Undo()
        {
            if (_commandHistory.Count == 0)
            {
                Console.WriteLine("Нет команд для отмены");
                return;
            }

            var command = _commandHistory.Pop();
            command.Undo();
            Console.WriteLine($"Отменена команда: {command.Description}");
        }

        public void ShowHistory()
        {
            if (_commandHistory.Count == 0)
            {
                Console.WriteLine("История команд пуста");
                return;
            }

            Console.WriteLine("История выполненных команд:");

            var historyList = _commandHistory.ToList();
            historyList.Reverse();

            for (int i = 0; i < historyList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {historyList[i].Description}");
            }
        }
        
        public void ClearHistory()
        {
            _commandHistory.Clear();
            Console.WriteLine("История команд очищена");
        }
    }
}