// Author: Connor Hay
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Gemini;

// Class for direct communication with the Google Gemini API
public class GeminiService : IAIService
{
    // Sends user prompt to Google Gemini
    public Task<string> SendPrompt(string input)
    {
        throw new NotImplementedException();
    }
}