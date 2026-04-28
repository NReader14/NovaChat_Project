// Author Zoe Gough 
using NovaChat.Controllers.Interfaces;
using NovaChat.Views.Components;
using NovaChat.Views.Components.Elements;
namespace NovaChat.Controllers.Account
{
    public class SettingsController : ISettingsViewModel
    {
        public bool IsOpen { get; private set; }

        public event Action? OnStateChanged;


        public void CloseSettings()
        {
            IsOpen = false;
            OnStateChanged?.Invoke();
        }

        public void OpenDialog()
        {
            IsOpen = true;
            OnStateChanged?.Invoke();
        }
    }
}
