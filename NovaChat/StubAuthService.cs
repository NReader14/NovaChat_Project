namespace NovaChat
{
    public class StubAuthService : IAuthService
    {
        public Task<bool> Register(string email, string password)
        {
          
            // simulate a failure test 
            if (email == "fail@Register.com")
            {
                return Task.FromResult(false);
            }
            //simulate a successful test 
            return Task.FromResult(true); 
        } 
    }
}
