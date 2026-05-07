// Author: Connor Hay
using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Repository;

// Repository class for handling Translation
public class TranslateRepository : ITranslateService<LanguageEnum>
{
    private IAIService _service;
    
    public TranslateRepository(IAIService service)
    {
        _service = service;
    }
    
    // Translates a string to a specified language
    public Task<string> Translate(string input, LanguageEnum language)
    {
        throw new NotImplementedException();
    }
}