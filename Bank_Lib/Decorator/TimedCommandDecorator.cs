using System;
using System.Diagnostics;

namespace Bank_Lib.Commands
{
    public class TimedCommandDecorator : CommandDecorator
    {
        public TimedCommandDecorator(ICommand decoratedCommand) 
            : base(decoratedCommand)
        {
        }

        public override void Execute()
        {
            var stopwatch = Stopwatch.StartNew();
            base.Execute();
            stopwatch.Stop();
            Console.WriteLine($"Команда '{Description}' выполнена за {stopwatch.ElapsedMilliseconds} мс");
        }

        public override void Undo()
        {
            var stopwatch = Stopwatch.StartNew();
            base.Undo();
            stopwatch.Stop();
            Console.WriteLine($"Отмена команды '{Description}' выполнена за {stopwatch.ElapsedMilliseconds} мс");
        }
    }
}