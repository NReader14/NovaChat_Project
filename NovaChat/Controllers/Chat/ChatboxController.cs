using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;
using NovaChat.Views.Components.Elements;

namespace NovaChat.Controllers.Chat;

public class ChatboxController
{
    private LanguageEnum? _selectedLanguage;
    private string _originalContent;
    private string _displayContent;
    private ITranslateService<LanguageEnum> _repository;
    private ChatboxState _state;
    private ChatboxView _chatboxView;
    private LanguageSelectDialogView _languageSelectDialogView;

    public ChatboxController(LanguageEnum? selectedLanguage, string originalContent, string displayContent, ITranslateService<LanguageEnum> repository, ChatboxState state, ChatboxView chatboxView, LanguageSelectDialogView languageSelectDialogView)
    {
        _selectedLanguage = selectedLanguage;
        _originalContent = originalContent;
        _displayContent = displayContent;
        _repository = repository;
        _state = state;
        _chatboxView = chatboxView;
        _languageSelectDialogView = languageSelectDialogView;
    }

    public void OpenLanguageDialog()
    {
        throw new NotImplementedException();
    }

    public void SetLanguage(LanguageEnum language)
    {
        throw new NotImplementedException();
    }

    public async Task ConfirmTranslation()
    {
        throw new NotImplementedException();
    }

    private void _setDisplayText(string text)
    {
        throw new NotImplementedException();
    }
}