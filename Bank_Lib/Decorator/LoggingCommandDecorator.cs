using System;

namespace Bank_Lib.Commands
{
    // Не придумала как использовать пока
    public class LoggingCommandDecorator : CommandDecorator
    {
        public LoggingCommandDecorator(ICommand decoratedCommand) 
            : base(decoratedCommand)
        {
        }

        public override void Execute()
        {
            Console.WriteLine($"[LOG] Начало выполнения: {Description}");
            base.Execute();
            Console.WriteLine($"[LOG] Завершение выполнения: {Description}");
        }

        public override void Undo()
        {
            Console.WriteLine($"[LOG] Начало отмены: {Description}");
            base.Undo();
            Console.WriteLine($"[LOG] Завершение отмены: {Description}");
        }
    }
}