namespace ShopApp.ConsoleUI.Helpers
{
    public class InputCancelledException : Exception
    {
        public InputCancelledException() : base("Operation cancelled by the user.")
        {
        }
    }
}
