namespace NovaChat
{
    public class StubAtChecker : IAtChecker 
    {
        public bool Check(string email)
        {
            // This is a stub implementation that always returns true
            return true;
        }
        //Stimulate a fail scenario for testing purposes 
        public bool CheckFail(string email)
        {
            // This is a stub implementation that always returns false if it does not contain an at symbol (@)
            return false;
        }
    }
}
