// Author: Connor Hay
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Enums;

namespace NovaChat.Fakes;

public class FakeLanguageSelectDialogViewModel : ILanguageSelectDialogViewModel
{
    // For notifying the UI layer to refresh the View
    public event Action? OnStateChanged;
    
    // Decides whether the Dialog UI shows or hides
    public bool IsOpen { get; private set; }
    
    // Opens the Dialog UI
    public void OpenDialog()
    {
        IsOpen = !IsOpen;
        OnStateChanged?.Invoke();
    }

    // Starts the translate process
    public async Task Translate()
    {
        Console.WriteLine($"Translated {nameof(FakeLanguageSelectDialogViewModel)}");
    }

    // Holds the current language of the chat
    public LanguageEnum SelectedLanguage { get => _selectedLanguage; set => _selectedLanguage = value; }
    public void SelectLanguage(LanguageEnum language)
    {
        _selectedLanguage = language;
        OnStateChanged?.Invoke();
    }

    private LanguageEnum _selectedLanguage = LanguageEnum.English;
}