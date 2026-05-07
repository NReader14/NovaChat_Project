// Author: Connor Hay
using System;
using NovaChat.Controllers.Checkers;
using NovaChat.Controllers.Interfaces;
namespace NovaTest.Account.PasswordComplexity;

public class UppercaseCheckerTest
{
    [Theory]
    [InlineData("T£@mW0rc")]
    [InlineData("£LmVdwnRB5UFZ_^q722YF9-uX'b].Q")]
    [InlineData("L!st3r")]
    [InlineData("P@$$W0RD")]
    [InlineData("P@ssword")]
    [InlineData("Pas5w0rd")]
    public void Uppercase_True(string passwd)
    {
        // Arrange
        IChecker<string> checker = new UppercaseChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.True(checkerResult);
    }

    [Theory]
    [InlineData("p@55word")]
    [InlineData("123345678?")]
    public void Uppercase_False(string passwd)
    {
        // Arrange
        IChecker<string> checker = new UppercaseChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.False(checkerResult);
    }
}
