// Author Zoe Gough 
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.ResetPassword
{
    public class ChangePasswordController
    {

        public void ChangePassword()
        {
            // TODO Implement
            SubmitReset submitReset = new SubmitReset();
            submitReset.Submit("Hello@Email.com");
        }
    }
}
