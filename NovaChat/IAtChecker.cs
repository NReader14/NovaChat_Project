namespace NovaChat
{
    public interface IAtChecker
    {
        // Interface to check if the email contains an at symbol (@) and if it does it will return the email as vaild
        //if not the Email will be recorded as invalid. 
        public bool Check(string email);

       
    }
}

