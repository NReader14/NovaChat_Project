using NovaChat.Model.Enums;

namespace NovaChat.Controllers.Interfaces
{
    public interface IFontViewModel :IDialogViewModel
    {
        public Task FontChange(FontEnum font, int size);
        public FontEnum SelectedFont { get; set; }
        public int SelectedFontSize { get; set; }
        public void SelectFont(FontEnum font);
        public event Func<Task>? OnAppearanceChanged;
        public bool IsOpen { get; }
        public void OpenDialog();

    }
}
