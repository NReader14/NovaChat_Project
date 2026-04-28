namespace NovaChat
{
    public class RegistrationController
    {
        //call the entire interface and not directly from the stub. 
        private readonly IAuthService _authService;
        private readonly IAtChecker _atChecker;
        private readonly IDotChecker _dotChecker;

        public RegistrationController(IAuthService authService)
        {
            _authService = authService;
        }


        //constructor injection to inject the dependency of the authentication service into the registration controller.
        public RegistrationController(IAuthService authService, IAtChecker atChecker, IDotChecker dotChecker)
        {
            _authService = authService;
            _atChecker = atChecker;
            _dotChecker = dotChecker;
        }
        //controller uses the service without realising that it is a sub.
        public async Task<bool> Register(string username, string email, string password)
        {
            // Call the authentication service to register the user
            bool isSuccess = await _authService.Register(email, password);
            return isSuccess; 
        }

        public async Task<bool> Register(string email, string password)
        {
            throw new NotImplementedException();
        }
    }
}
