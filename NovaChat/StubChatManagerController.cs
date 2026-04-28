using NovaChat.Views.Components;
namespace NovaChat
{
    public class StubChatManagerController
    {
        //Creating a stubChatManagerController which is used to test the chat manager page 
        public List<ChatWindowView.ChatmessagePlaceHolder> LoadChatHistory()
        {
            //A fake list is used to run to show the display of the UI
            return new List<ChatWindowView.ChatmessagePlaceHolder>
                {
                    new ChatWindowView.ChatmessagePlaceHolder {Sendername ="", Text= "Welcome to the Application" }
                };
        }

        //The fake model is used to send a message 
        public async Task<bool> SendMessage(ChatWindowView.ChatmessagePlaceHolder newMessage)
        {
            //if statement is used to reject empty messages
            if (string.IsNullOrWhiteSpace(newMessage.Text))
            {
                return false;
            }
            return await Task.FromResult(true);
        }
    }
}
