using NovaChat.Fakes;

namespace NovaChat.Controllers.ResetPassword
{
    public class SubmitReset
    {
        FakeResetPassword _fakeResetPassword;
         public SubmitReset(string email, string username)
        {
            _fakeResetPassword = new FakeResetPassword(email, username);
        }
        
        public void Submit()
        {
            _fakeResetPassword.ResetPassword();
        }
    }
}
