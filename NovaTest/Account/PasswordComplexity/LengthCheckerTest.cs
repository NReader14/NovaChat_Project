// Author: Connor Hay
using System;

using NovaChat.Controllers.Checkers;
using NovaChat.Controllers.Interfaces;

namespace NovaTest.Account.PasswordComplexity;

public class LengthCheckerTest
{
    [Theory]
    [InlineData("T£@mW0rc")]
    [InlineData("£LmVdwnRB5UFZ_^q722YF9-uX'b].Q")]
    [InlineData("P@$$W0RD")]
    [InlineData("p@55word")]
    [InlineData("P@ssword")]
    [InlineData("Pas5w0rd")]
    public void Length_True(string passwd)
    {
        // Arrange
        IChecker<string> checker = new LengthChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.True(checkerResult);
    }

    [Theory]
    [InlineData("L!st3r")]
    public void Length_False(string passwd)
    {
        // Arrange
        IChecker<string> checker = new LengthChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.False(checkerResult);
    }

}
