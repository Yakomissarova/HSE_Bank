using System.Collections.Generic;
using System.Linq;

namespace Bank_Lib.Commands
{
    public class CommandInvoker
{
    private readonly Stack<ICommand> _commandHistory = new Stack<ICommand>();
    private readonly Stack<ICommand> _redoStack = new Stack<ICommand>();

    public void ExecuteCommand(ICommand command, bool measureTime = false)
    {
        ICommand commandToExecute = measureTime 
            ? new TimedCommandDecorator(command) 
            : command;

        commandToExecute.Execute();
        _commandHistory.Push(command);
        _redoStack.Clear();
    }

    public void Undo()
    {
        if (_commandHistory.Count == 0)
        {
            Console.WriteLine("Нет команд для отмены");
            return;
        }

        var command = _commandHistory.Pop();
        command.Undo();  // Отменяем оригинальную команду
        _redoStack.Push(command);
        Console.WriteLine($"Отменена команда: {command.Description}");
    }

    public void Redo()
    {
        if (_redoStack.Count == 0)
        {
            Console.WriteLine("Нет команд для повтора");
            return;
        }

        var command = _redoStack.Pop();
        command.Execute();
        _commandHistory.Push(command);
        Console.WriteLine($"Повторена команда: {command.Description}");
    }

    public void ShowHistory()
    {
        if (_commandHistory.Count == 0 && _redoStack.Count == 0)
        {
            Console.WriteLine("История команд пуста");
            return;
        }

        Console.WriteLine("=== История выполненных команд ===");
        
        
        var historyList = _commandHistory.ToList();
        historyList.Reverse();

        for (int i = 0; i < historyList.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {historyList[i].Description}");
        }

        if (_redoStack.Count > 0)
        {
            Console.WriteLine("\n=== Команды доступные для повтора ===");
            var redoList = _redoStack.ToList();
            redoList.Reverse();

            for (int i = 0; i < redoList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {redoList[i].Description}");
            }
        }
    }

    public void ClearHistory()
    {
        _commandHistory.Clear();
        _redoStack.Clear();
        Console.WriteLine("История команд очищена");
    }
}
}