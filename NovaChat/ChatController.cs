using Microsoft.AspNetCore.Identity.UI.Services;
using NovaChat;
using System.Collections.Generic;
using NovaChat.Views.Components; 
namespace NovaChat
{
    public class ChatController
    {
        //Creating a fake method which is used to load the history of the chat when the page is opened 
        //Stub: Loads room history for UI testing. 
        public List<ChatWindowView.ChatmessagePlaceHolder> LoadChatHistory()
        {
            //A fake list is used to run to show the display of the UI
            return new List<ChatWindowView.ChatmessagePlaceHolder>
            {
                new ChatWindowView.ChatmessagePlaceHolder {Sendername ="", Text= "Welcome to the Application" }
            };
        }

        //The fake model is used to send a message to the chat. 
        //Stub: Validates and sends a message to the chat.
        public async Task<bool> SendMessage(ChatWindowView.ChatmessagePlaceHolder newMessage)
        {
            //reject empty messages
            if (string.IsNullOrWhiteSpace(newMessage.Text))
            {
                return false;
            }
            return await Task.FromResult(true);
        }

    }
}

