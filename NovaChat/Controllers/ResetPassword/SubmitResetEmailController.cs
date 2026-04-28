// Author Zoe Gough 
using NovaChat.Views.Components.Elements.Interfaces;

namespace NovaChat.Controllers.ResetPassword
{
    public class SubmitResetEmailController
    {
        

        public void SubmitResetEmail()
        {
            SubmitReset submitReset = new SubmitReset();
            submitReset.Submit();
        }
    }
}
