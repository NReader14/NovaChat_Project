// Author: Connor Hay
using FirebaseAdmin.Auth;
using Moq;
using NovaChat.Model.Auth;
using NovaChat.Model.Interfaces;

namespace NovaTest.Account;

public class FirebaseAuthServiceTest
{
    [Fact]
    public async Task ResetPassword()
    {
        // Arrange
        Mock<FirebaseAuth> mock = new Mock<FirebaseAuth>();
        IAuthResetPasswordService auth = new FirebaseAuthService(mock.Object);

        // Act
        await auth.ResetPassword(It.IsAny<string>());

        // Assert
        mock.Verify(m => m.GeneratePasswordResetLinkAsync(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task Login()
    {
        // Arrange
        Mock<FirebaseAuth> mock = new Mock<FirebaseAuth>();
        IAuthLoginService auth = new FirebaseAuthService(mock.Object);

        // Act
        await auth.Login(It.IsAny<string>(), It.IsAny<string>());

        // Assert
        // TODO: Get Firebase Authentication working
        // mock.Verify(m => m.(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task Register()
    {
        // Arrange
        Mock<FirebaseAuth> mock = new Mock<FirebaseAuth>();
        IAuthRegisterService auth = new FirebaseAuthService(mock.Object);

        // Act
        await auth.Register(It.IsAny<string>(), It.IsAny<string>());

        // Assert
        mock.Verify(m => m.CreateUserAsync(new UserRecordArgs
        {
            Email = It.IsAny<string>(),
            Password = It.IsAny<string>(),
        }), Times.Once);
    }
}