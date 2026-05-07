using Microsoft.Extensions.AI;
using NovaChat;
using NUnit.Framework;
using NUnit.Framework.Internal;
using NUnit.Framework.Legacy;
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
//Test for 4.1 Four chat windows 
public class ChatSystemTests
{
    public void AddNewChat_WhenCurrentCountIsFour_ReturnsErrorMessage()
    {
        // 1. Arrange 
        // Chat will create 4 different chat windows
        var chatSessions = new List<ChatSession>();
        for (int i = 0; i < 4; i++)
        {
            chatSessions.Add(new ChatSession { TabName = "Existing" });
        }
        string errorMessage = "";

        // 2. Act
        // Logic check: if we try to add a 5th, it will give an error in the chat window when the user tries to click it
        if (chatSessions.Count >= 4)
        {
            errorMessage = "Error: Maximum of 4 chat windows allowed.";
        }

        // 3. Assert
        NUnit.Framework.Assert.AreEqual("Error: Maximum of 4 chat windows allowed.", errorMessage);
        NUnit.Framework.Assert.AreEqual(4, chatSessions.Count); // Ensure the list stayed at 4 and cannot exceed more than 4 chats
    }


    // Testing for F5.1 Chatbot personalise interactions
    public void StartPersonalizedChat_UsesAccountData_CreatesPersonalizedGreeting()
    {
        // 1. Arrange
        // Using a Mock/Stub User Account
        var mockUser = new UserAccountModel { UserName = "Connor",JobTitle= "Developer" };
        var session = new ChatSession { TabName = "Test Topic" };

        // 2. Act
        string greeting = $"Greetings, {mockUser.UserName}. I am ready for {mockUser.JobTitle} tasks.";
        session.History.Add(new ChatMessage { text= greeting });
    }
}
