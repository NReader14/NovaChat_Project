// Author Zoe Gough 
using NovaChat.Controllers.Interfaces;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.ResetPassword
{
    public class ResetButtonController : IResetButtonControler // Controller for the reset button, manages the state of the reset password dialog
    {
        public bool IsOpen { get; private set; }

        public event Action? OnStateChanged;

        public void OpenDialog()
        {
            IsOpen = true;
            OnStateChanged?.Invoke();
        }
        public void CloseDialog()
        {
            IsOpen = false;
            OnStateChanged?.Invoke();
        }
    }
}
