using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Enums;

namespace NovaChat.Fakes;

public class FakeLanguageSelectDialogViewModel : ILanguageSelectDialogViewModel
{
    public event Action? OnStateChanged;
    public bool IsOpen { get; private set; }
    public void OpenDialog()
    {
        IsOpen = !IsOpen;
        OnStateChanged?.Invoke();
    }

    public async Task Translate()
    {
        Console.WriteLine($"Translated {nameof(FakeLanguageSelectDialogViewModel)}");
    }

    public LanguageEnum SelectedLanguage { get => _selectedLanguage; set => _selectedLanguage = value; }
    public void SelectLanguage(LanguageEnum language)
    {
        _selectedLanguage = language;
        OnStateChanged?.Invoke();
    }

    private LanguageEnum _selectedLanguage = LanguageEnum.English;
}