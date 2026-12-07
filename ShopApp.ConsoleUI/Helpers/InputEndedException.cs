namespace ShopApp.ConsoleUI.Helpers
{
    public class InputEndedException : Exception
    {
        public InputEndedException() : base("Console input ended.")
        {
        }
    }
}
