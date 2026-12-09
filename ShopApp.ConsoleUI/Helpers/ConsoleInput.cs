using ShopApp.Application.Exceptions;
using ShopApp.ConsoleUI.Constants;
using ShopApp.ConsoleUI.Extensions;

namespace ShopApp.ConsoleUI.Helpers
{
    public static class ConsoleInput
    {
        private static readonly bool IsInteractive = InitializeInteractiveInput();

        public static string ReadString(string prompt)
        {
            Console.Write(prompt);

            string? line = IsInteractive
                ? ReadLineFromKeys(() => Console.ReadKey(intercept: true))
                : Console.ReadLine();

            if (line is null)
                throw new InputEndedException();

            return line.Trim();
        }

        private static bool InitializeInteractiveInput()
        {
            if (Console.IsInputRedirected)
                return false;

            try
            {
                Console.TreatControlCAsInput = true;
                return true;
            }
            catch (Exception ex) when (ex is IOException or InvalidOperationException or PlatformNotSupportedException)
            {
                return false;
            }
        }

        private static string ReadLineFromKeys(Func<ConsoleKeyInfo> readKey)
        {
            var buffer = new System.Text.StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = readKey();

                if (IsControlCombination(key))
                    continue;

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return buffer.ToString();
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (buffer.Length > 0)
                    {
                        buffer.Length--;
                        Console.Write("\b \b");
                    }

                    continue;
                }

                if (char.IsControl(key.KeyChar))
                    continue;

                buffer.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        private static bool IsControlCombination(ConsoleKeyInfo key)
        {
            bool control = key.Modifiers.HasFlag(ConsoleModifiers.Control);
            bool alt = key.Modifiers.HasFlag(ConsoleModifiers.Alt);

            return control && !alt;
        }

        public static int ReadInt(string prompt, string errorMessage = UiMessages.InvalidInteger)
        {
            while (true)
            {
                int? value = ReadOptionalInt(prompt, errorMessage, allowEmpty: false);

                if (value.HasValue)
                    return value.Value;
            }
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                decimal? value = ReadOptionalDecimal(prompt, allowEmpty: false);

                if (value.HasValue)
                    return value.Value;
            }
        }

        public static int ReadIntInRange(string prompt, int min, int max, string errorMessage)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                ConsoleOutput.Error(errorMessage);
            }
        }

        public static string? ReadOptionalString(string prompt)
        {
            string input = ReadString(prompt);

            return input.Length == 0 ? null : input;
        }

        public static int? ReadOptionalInt(string prompt, string errorMessage = UiMessages.InvalidInteger, bool allowEmpty = true)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (input.Length == 0 && allowEmpty)
                    return null;

                if (int.TryParse(input, out int value))
                    return value;

                ConsoleOutput.Error(errorMessage);
                ConfirmRetry();
            }
        }

        public static decimal? ReadOptionalDecimal(string prompt, bool allowEmpty = true)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (input.Length == 0 && allowEmpty)
                    return null;

                if (input.TryParseDecimalFlexible(out decimal value))
                    return value;

                ConsoleOutput.Error(UiMessages.InvalidDecimal);
                ConfirmRetry();
            }
        }

        public static T ReadValid<T>(Func<T> read, Action<T> validate)
        {
            while (true)
            {
                T value = read();

                if (TryValidate(value, validate))
                    return value;
            }
        }

        public static T? ReadValidOptional<T>(Func<T?> read, Action<T> validate) where T : struct
        {
            while (true)
            {
                T? value = read();

                if (value is null)
                    return null;

                if (TryValidate(value.Value, validate))
                    return value;
            }
        }

        public static string? ReadValidOptionalText(Func<string?> read, Action<string> validate)
        {
            while (true)
            {
                string? value = read();

                if (value is null)
                    return null;

                if (TryValidate(value, validate))
                    return value;
            }
        }

        public static bool Confirm(string prompt)
        {
            while (true)
            {
                string answer = ReadString(prompt);

                if (IsAnyOf(answer, "b", "bəli", "beli"))
                    return true;

                if (IsAnyOf(answer, "x", "xeyr"))
                    return false;

                ConsoleOutput.Error(UiMessages.InvalidConfirm);
            }
        }

        private static bool IsAnyOf(string answer, params string[] options)
        {
            return options.Any(option => answer.Equals(option, StringComparison.OrdinalIgnoreCase));
        }

        public static void RunWithRetry(Action operation)
        {
            while (!TryRun(operation))
            {
            }
        }

        private static bool TryValidate<T>(T value, Action<T> validate)
        {
            return TryRun(() => validate(value));
        }

        private static bool TryRun(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex) when (ex is ValidationException or NotFoundException or BusinessRuleException)
            {
                ConsoleOutput.Error(ex.Message);
                ConfirmRetry();
                return false;
            }
        }

        private static void ConfirmRetry()
        {
            while (true)
            {
                string answer = ReadString(UiMessages.PromptRetry);

                if (answer.Length == 0)
                    return;

                if (IsAnyOf(answer, "x", "xeyr"))
                    throw new InputCancelledException();

                ConsoleOutput.Error(UiMessages.InvalidRetryAnswer);
            }
        }
    }
}
