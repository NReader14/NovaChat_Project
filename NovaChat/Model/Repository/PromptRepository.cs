// Author: Connor Hay
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Repository;

// Repository class for User prompt
public class PromptRepository : IAIService
{
    private IAIService _aiService;

    public PromptRepository(IAIService aiService)
    {
        _aiService = aiService;
    }

    // Sends user prompt to AI Service
    public Task<string> SendPrompt(string input)
    {
        throw new NotImplementedException();
    }
}