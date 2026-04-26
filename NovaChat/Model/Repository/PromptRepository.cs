using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Repository;

public class PromptRepository : IAIService
{
    private IAIService _aiService;

    public PromptRepository(IAIService aiService)
    {
        _aiService = aiService;
    }

    public Task<string> SendPrompt(string input)
    {
        throw new NotImplementedException();
    }
}