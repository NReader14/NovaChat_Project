using NovaChat;
namespace NovaTest;

public class RegistrationTests 
{
    [Fact]
    public async Task SubmitRegistration_MissingAtSymbol_ReturnsFalse()
    {
        //Arrange using stubs 
        IAuthService authService = new StubAuthService();
        IAtChecker atChecker = new StubAtChecker();
        IDotChecker dotChecker = new StubDotChecker();

        //building controller with stubs 
        RegistrationController registrationController = new RegistrationController(authService, atChecker, dotChecker);

        //using the trigger word to create a fail scenario.  
        string username = "username";
        string email = "testemail.com"; // Missing '@' symbol
        string password = "password123"; 

        //Act: Button is pushed 
        bool actualResult = await registrationController.Register(username, email, password); 


    }
}
