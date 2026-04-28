// Author Zoe Gough 
using NovaChat.Controllers.Interfaces;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.ResetPassword 
{
    public class SubmitResetEmailController: ISubmitResetEmail
    {
        public string Email { get; set; }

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

        public void SubmitResetEmail()
        {
            Email = Email.Trim();
            SubmitReset submitReset = new SubmitReset();
            submitReset.Submit(Email);
        }
    }
}
