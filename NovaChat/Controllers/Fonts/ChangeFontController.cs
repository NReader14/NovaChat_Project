// Author Zoe Gough  OpenAI (2026) ChatGPT response to query about Blazor global font setting using MVVM. 28 April. Available at: https://chat.openai.com/ (Accessed: 28 April 2026).
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Enums;
using NovaChat.Model.Fonts;
using NovaChat.Model.Repository;
using NovaChat.Views.Components.Elements;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.Fonts
{
    public class ChangeFontController : IFontViewModel // Controller class for managing font changes in the application
    {

        FontEnum _SelectedFont { get; set; }


        public ConfigModel ConfigModel { get; set; } = new ConfigModel();
        FontEnum IFontViewModel.SelectedFont { get => _SelectedFont; set => _SelectedFont = value; }
        public bool IsOpen { get; private set; }

        public int SelectedFontSize { get => ConfigModel.FontSize; set => ConfigModel.FontSize = value; }

        public event Func<Task>? OnAppearanceChanged;
        public event Action? OnStateChanged;

        event Func<Task>? IFontViewModel;
        public void OpenDialog() // Method to open the font change dialog and notify subscribers of the state change
        {
            IsOpen = true;
            OnStateChanged?.Invoke();
        }


        private async Task Notify() // Method to notify subscribers of appearance changes
        {
            if (OnAppearanceChanged != null)
            {

                await OnAppearanceChanged.Invoke();
            }

        }



        public void SelectFont(FontEnum font) // Method to select a font and notify subscribers of the state change
        {
           _SelectedFont = font;
           OnStateChanged?.Invoke();
        }


        public async Task FontChange(FontEnum font, int size) // Method to change the font and size, update the configuration model, and notify subscribers of the appearance change
        {
            ConfigModel.FontFace = font;
            ConfigModel.FontSize = size;
            await Notify();
        }
    }
}
