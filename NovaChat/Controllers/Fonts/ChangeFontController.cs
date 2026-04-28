using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Enums;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.Fonts
{
    public class ChangeFontController : IFontViewModel
    {

        FontEnum IFontViewModel.SelectedFont { get;  set; }

        bool IDialogViewModel.IsOpen => throw new NotImplementedException();

        public event Action? OnStateChanged;

        public Task FontChange()
        {
            throw new NotImplementedException();
        }

        public void OpenDialog()
        {
            throw new NotImplementedException();
        }

        public void SelectFont(FontEnum font)
        {
            throw new NotImplementedException();
        }
    }
}
