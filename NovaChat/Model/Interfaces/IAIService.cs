// Author Zoe Gough 
namespace NovaChat.Model.Interfaces
{
    public interface IAIService
    {
        public Task<string> SendPrompt(string input);
    }
}
