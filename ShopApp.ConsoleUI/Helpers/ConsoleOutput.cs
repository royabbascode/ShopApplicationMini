namespace ShopApp.ConsoleUI.Helpers
{
    public static class ConsoleOutput
    {
        public static void Info(string message)
        {
            Console.WriteLine(message);
        }

        public static void Success(string message)
        {
            Write(message, ConsoleColor.Green);
        }

        public static void Error(string message)
        {
            Write(message, ConsoleColor.Red);
        }

        private static void Write(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
