using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Repository;

public class TranslateRepository : ITranslateService<LanguageEnum>
{
    private IAIService _service;
    
    public TranslateRepository(IAIService service)
    {
        _service = service;
    }
    
    public Task<string> Translate(string input, LanguageEnum language)
    {
        throw new NotImplementedException();
    }
}