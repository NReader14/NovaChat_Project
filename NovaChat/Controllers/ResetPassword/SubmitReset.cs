// Author Zoe Gough 
using NovaChat.Fakes;

namespace NovaChat.Controllers.ResetPassword  // Controller for handling password reset requests
{
    public class SubmitReset
    {
        FakeResetPassword _fakeResetPassword;
         public SubmitReset()
        {
            _fakeResetPassword = new FakeResetPassword();
        }
        
        public void Submit(string email)
        {
            _fakeResetPassword.ResetPassword(email);
        }
    }
}
