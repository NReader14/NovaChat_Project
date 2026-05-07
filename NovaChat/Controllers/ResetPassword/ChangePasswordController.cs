// Author Zoe Gough 
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.ResetPassword
{
    public class ChangePasswordController // Controller class for handling password change requests
    {

        public void ChangePassword() // Method to handle the password change process
        {
            
            SubmitReset submitReset = new SubmitReset();
            submitReset.Submit("Hello@Email.com");
        }
    }
}
