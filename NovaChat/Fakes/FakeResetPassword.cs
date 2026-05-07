namespace NovaChat.Fakes
{
    public class FakeResetPassword
    {

        public void ResetPassword(string email) // Fake implementation of the ResetPassword method that simulates sending a reset password link to the provided email address
        {
            Console.WriteLine("Sent reset password link to " + email);
        }
    }
}
