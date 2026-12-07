using ShopApp.ConsoleUI.Constants;
using ShopApp.ConsoleUI.Extensions;

namespace ShopApp.ConsoleUI.Helpers
{
    public static class ConsoleInput
    {
        /// <summary>
        /// Reads a trimmed line. Empty input is returned as-is: validating it is the service's job.
        /// </summary>
        public static string ReadString(string prompt)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();

            if (line is null)
                throw new InputEndedException();

            return line.Trim();
        }

        public static int ReadInt(string prompt, string errorMessage = UiMessages.InvalidInteger)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (int.TryParse(input, out int value))
                    return value;

                ConsoleOutput.Error(errorMessage);
            }
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (input.TryParseDecimalFlexible(out decimal value))
                    return value;

                ConsoleOutput.Error(UiMessages.InvalidDecimal);
            }
        }
    }
}
