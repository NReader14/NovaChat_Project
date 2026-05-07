// Author: Connor Hay
using NovaChat.Controllers.Account.PasswordComplexity;
using NovaChat.Controllers.Checkers;
using NovaChat.Controllers.Interfaces;
namespace NovaTest.Account.PasswordComplexity;

public class PasswordComplexityCheckerTest
{
    [Theory]
    [InlineData("T£@mW0rc")]
    [InlineData("£LmVdwnRB5UFZ_^q722YF9-uX'b].Q")]
    public void Complexity_True(string passwd)
    {
        // Arrange
        IChecker<string> checker = new PasswordComplexityChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.True(checkerResult);
    }

    [Theory]
    [InlineData("L!st3r")]
    [InlineData("P@$$W0RD")]
    [InlineData("p@55word")]
    [InlineData("P@ssword")]
    [InlineData("Pas5w0rd")]
    [InlineData("123345678?")]
    public void Complexity_False(string passwd)
    {
        // Arrange
        IChecker<string> checker = new PasswordComplexityChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.False(checkerResult);
    }
}
