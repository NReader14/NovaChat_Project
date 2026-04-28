namespace NovaChat
{
    //Interface to check if the email contains a dot (.) and if it does it will return the email as vaild.
    public interface IDotChecker
    {
        //checks if email has a dot in it to ensure it is a valid email address. 
        public bool Check(string email);
    }
}
