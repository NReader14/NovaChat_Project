// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IAIService // Interface for AI service that defines a method for sending prompts and receiving responses
    {
        public Task<string> SendPrompt(string input); // Method to send a prompt to the AI service and receive a response
    }
}
