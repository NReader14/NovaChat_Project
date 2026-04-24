using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.Repository;

public class TranslateRepository : ITranslateService<LanguageEnum>
{
    public Task<string> Translate(string input, LanguageEnum language)
    {
        throw new NotImplementedException();
    }
}