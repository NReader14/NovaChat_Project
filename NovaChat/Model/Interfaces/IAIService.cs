namespace NovaChat.Model.Interfaces
{
    public interface IAIService
    {
        public Task<string> sendPrompt(string input);
    }
}
