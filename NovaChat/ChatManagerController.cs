using System.Linq.Expressions;
using NovaChat.Views.Components;
namespace NovaChat;
    public class ChatManagerController : IChatManagerController
    {
        public ChatManagerController()
        { 
        }

        public List<UserAccountModel> GetOnlineUsers()
        {
            throw new NotImplementedException();
        }

        public bool JoinChat(UserAccountModel user)
        {
            throw new NotImplementedException();
        }

        public void LeaveChat(UserAccountModel user)
        {
            throw new NotImplementedException();
        }

        public List<ChatWindowView.ChatmessagePlaceHolder> LoadChatHistory()
        {
            //STUB: A fake list is used to run to show the display of the UI and returns the mock Data 
            return new List<ChatWindowView.ChatmessagePlaceHolder>
                {
                    new ChatWindowView.ChatmessagePlaceHolder {Sendername ="", Text= "Welcome to the Application" }
                };
        }

        public async Task<bool> SendMessage(ChatWindowView.ChatmessagePlaceHolder newMessage)
        {
            //validate the message to ensure it is not empty or whitespace of ongoing messages. 
            if (newMessage == null || string.IsNullOrWhiteSpace(newMessage.Text))
            {
                return false;
            }
            return await Task.FromResult(true);
        }
    }
