namespace NovaChat.Fakes
{
    public class FakeResetPassword
    {

        public void ResetPassword(string email)
        {
            Console.WriteLine("Sent reset password link to " + email);
        }
    }
}
