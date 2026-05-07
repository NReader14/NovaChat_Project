// Author Zoe Gough 
using NovaChat.Controllers.Interfaces;
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.ResetPassword 
{
    public class SubmitResetEmailController: ISubmitResetEmail // Controller class for handling the submission of a reset email
    {
       

        public bool IsOpen { get; private set; }
        private string _email;
        public string Email { get => _email; set => _email = value; }

       

        public event Action? OnStateChanged;
       public SubmitResetEmailController()
        {
            IsOpen = false;
            _email = string.Empty;
        }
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
            
            SubmitReset submitReset = new SubmitReset();
            submitReset.Submit(Email);
        }
    }
}
