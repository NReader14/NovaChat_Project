using NovaChat.Model.Enums;

namespace NovaChat.Controllers.Interfaces
{
    public interface IFontViewModel :IDialogViewModel
    {
        public Task FontChange();
        public FontEnum SelectedFont { get; set; }
        public void SelectFont(FontEnum font);
    }
}
