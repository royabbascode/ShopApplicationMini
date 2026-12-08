using ShopApp.ConsoleUI.Constants;

namespace ShopApp.ConsoleUI.Helpers
{
    public class InputCancelledException : Exception
    {
        public InputCancelledException() : base(UiMessages.OperationCancelled)
        {
        }
    }
}
