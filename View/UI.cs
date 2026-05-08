namespace Banking_System
{
    public static class UI
    {
        public static void Success(string msg) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("  ✔ " + msg); Console.ResetColor(); }
        public static void Error(string msg) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("  ✘ " + msg); Console.ResetColor(); }
        public static void Warn(string msg) { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("  ⚠ " + msg); Console.ResetColor(); }
        public static void Info(string msg) { Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("  " + msg); Console.ResetColor(); }

        public static void Header(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ╔══════════════════════════════════╗");
            Console.WriteLine($"  ║  {title,-32}║");
            Console.WriteLine("  ╚══════════════════════════════════╝");
            Console.ResetColor();
        }

        /// <summary>Read a decimal, returning null on invalid input.</summary>
        public static decimal? ReadDecimal(string prompt)
        {
            Console.Write("  " + prompt);
            return decimal.TryParse(Console.ReadLine(), out var v) ? v : (decimal?)null;
        }

        /// <summary>Read an int, returning null on invalid input.</summary>
        public static int? ReadInt(string prompt)
        {
            Console.Write("  " + prompt);
            return int.TryParse(Console.ReadLine(), out var v) ? v : (int?)null;
        }

        /// <summary>Read a masked PIN (shows * characters).</summary>
        public static string ReadPin(string prompt)
        {
            Console.Write("  " + prompt);
            var pin = "";
            ConsoleKeyInfo key;
            while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace && pin.Length > 0)
                { pin = pin[..^1]; Console.Write("\b \b"); }
                else if (char.IsDigit(key.KeyChar) && pin.Length < 6)
                { pin += key.KeyChar; Console.Write("*"); }
            }
            Console.WriteLine();
            return pin;
        }
    }
}