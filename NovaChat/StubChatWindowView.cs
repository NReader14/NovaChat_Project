using NovaChat.Views.Components;

namespace NovaChat
{
    public class StubChatWindowView : ChatWindowView
    {
        public string MessageInput { get; set; }
        public event EventHandler SendButtonClicked;
        public void DisplayMessage(string message)
        {
            // Stub implementation: Do nothing or log the message
            MessageInput = message;

        }
        public void ShowError(string errorMessage)
        {
            // Stub implementation: Do nothing or log the error message
            MessageInput = errorMessage;
        }
        public void ShowMessage(string message)
        {
            // Stub implementation: Do nothing or log the message
            MessageInput = message; 
        }
        public void SimulateSendButtonClick()
        {
            SendButtonClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
