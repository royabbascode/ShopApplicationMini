using ShopApp.ConsoleUI.Constants;

namespace ShopApp.ConsoleUI.Helpers
{
    public class InputEndedException : Exception
    {
        public InputEndedException() : base(UiMessages.InputEnded)
        {
        }
    }
}
