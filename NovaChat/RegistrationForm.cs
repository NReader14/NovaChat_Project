namespace NovaChat
{
    public class RegistrationForm 
    {
        //The registration form interacts with the registration controller to handle user registration.
        private RegistrationController _registrationController;

        public RegistrationForm()
        {

            // Initialize the registration controller, IauthService, Iatchecker and IdotChecker with the stub authentication service
            IAuthService authservice = new StubAuthService();
            IAtChecker myAtChecker = new StubAtChecker();
            IDotChecker myDotChecker = new StubDotChecker();
            _registrationController = new RegistrationController(authservice, myAtChecker, myDotChecker);
        }

        public async Task<bool> Submit(string userName,string email, string password)
        {
            // Calls the registration controller to handle the registration logic
            bool isRegistered = await _registrationController.Register(userName,email, password);
            return isRegistered;
        }
    }
}
