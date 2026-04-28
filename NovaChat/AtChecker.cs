namespace NovaChat
{
    public class AtChecker
    {
        public bool Check(string email)
        {
            // Check if the email contains an at symbol (@) to ensure the email is valid
            return email.Contains("@");
        }
    }
}
