// Author: Connor Hay
using NovaChat.Model.Enums;

namespace NovaChat.Controllers.Interfaces;

public interface ILanguageSelectDialogViewModel : IDialogViewModel
{
    public Task Translate();
    public LanguageEnum SelectedLanguage { get; set; }
    public void SelectLanguage(LanguageEnum language);
}