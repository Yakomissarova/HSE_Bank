using System;
using System.Globalization;

namespace HSE_Bank_Console.Helpers
{
    public static class ConsoleHelper
    {
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                WriteError("Значение не может быть пустым. Попробуйте ещё раз.");
            }
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out var v)) return v;
                WriteError("Введите корректное целое число.");
            }
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                // Allow both comma and dot
                s = s?.Replace(',', '.');
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v)) return v;
                WriteError("Введите корректное число (например: 1200.50).");
            }
        }

        public static void Pause(string message = "\nНажмите любую клавишу для продолжения...")
        {
            Console.WriteLine(message);
            Console.ReadKey(true);
        }

        public static void WriteError(string text)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ForegroundColor = prev;
        }

        public static void WriteInfo(string text)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ForegroundColor = prev;
        }
    }
}
