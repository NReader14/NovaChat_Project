namespace NovaChat.Fakes
{
    public class FakeResetPassword
    {
        private string _email;
        private string _username;
        public FakeResetPassword(string email,string username) 
        {
            _email = email;
            _username = username;
        }
        public void ResetPassword()
        {
            Console.WriteLine(_email + "Sent reset password link to " + _username);
        }
    }
}
