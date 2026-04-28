namespace NovaChat
{
    public class DotChecker
    {
        public bool Check(string email)
        {
            // This method checks if the email contains a dot (.) character, which is a common requirement for valid email addresses.
            return email.Contains(".");
        }
    }
}
