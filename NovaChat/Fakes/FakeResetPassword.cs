namespace NovaChat.Fakes
{
    public class FakeResetPassword
    {

        public void ResetPassword(string email)
        {
            Console.WriteLine(email + "Sent reset password link to ");
        }
    }
}
