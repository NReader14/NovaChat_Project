// Author: Connor Hay
using System;
using NovaChat.Controllers.Checkers;
using NovaChat.Controllers.Interfaces;
namespace NovaTest.Account.PasswordComplexity;

public class NumericCheckerTest
{
    [Theory]
    [InlineData("T£@mW0rc")]
    [InlineData("£LmVdwnRB5UFZ_^q722YF9-uX'b].Q")]
    [InlineData("L!st3r")]
    [InlineData("P@$$W0RD")]
    [InlineData("p@55word")]
    [InlineData("Pas5w0rd")]
    public void Numeric_True(string passwd)
    {
        // Arrange
        IChecker<string> checker = new NumericChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.True(checkerResult);
    }

    [Theory]
    [InlineData("P@ssword")]
    public void Numeric_False(string passwd)
    {
        // Arrange
        IChecker<string> checker = new NumericChecker();

        // Act
        bool checkerResult = checker.Check(passwd);

        // Assert
        Assert.False(checkerResult);
    }
}
