// Author: Connor Hay
using Moq;
using NovaChat.Controllers.Account;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Account;

namespace NovaTest.Account;

public class ConvertUserModelToDictTest
{
    [Fact]
    public void Convert()
    {
        // Arrange
        IConverter<UserModel, Dictionary<string, object>> converter = new ConvertUserModelToDict();
        
        // Act
        Dictionary<string, object> result = converter.Convert(It.IsAny<UserModel>());

        // Assert
        Assert.True(result.Count > 0);
    }
}