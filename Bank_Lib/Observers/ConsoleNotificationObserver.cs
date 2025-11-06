
namespace Bank_Lib.Observers
{
    // Вывод в консоль информации о выполненной коменде
    public class ConsoleNotificationObserver : IObserver
    {
        public void Update(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"[Событие] {message}");
            Console.ResetColor();
        }
    }
}