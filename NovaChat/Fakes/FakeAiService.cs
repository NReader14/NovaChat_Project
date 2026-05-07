using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

public class FakeAiService : IAIService
{
    public async Task<string> SendPrompt(string input)
    {
        return "It is Wednesday my dudes...*moaning noises*";
    }
}