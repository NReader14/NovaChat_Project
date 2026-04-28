using NovaChat;
namespace NovaTest;

[TestClass]
public class RegistrationTests 
{
    [TestMethod]
    public async Task SubmitRegistration_MissingAtSymbol_ReturnsFalse()
    {
        //Arrange using stubs 
        IAuthService authService = new StubAuthService();
        IAtChecker atChecker = new StubAtChecker();
        IDotChecker dotChecker = new StubDotChecker();

        //building controller with stubs 
        RegistrationController registrationController = new RegistrationController(authService);

        //using the trigger word to create a fail scenario.  
        string email = "testemail.com"; // Missing '@' symbol
        string password = "password123"; 

        //Act: Button is pushed 
        bool actualResult = await registrationController.Register(email, password); 


    }
}
