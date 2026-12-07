namespace ShopApp.ConsoleUI.Helpers
{
    /// <summary>
    /// Thrown when the console input stream is closed (Console.ReadLine returned null),
    /// for example after Ctrl+Z or when redirected input runs out.
    /// </summary>
    public class InputEndedException : Exception
    {
        public InputEndedException() : base("Console input ended.")
        {
        }
    }
}
