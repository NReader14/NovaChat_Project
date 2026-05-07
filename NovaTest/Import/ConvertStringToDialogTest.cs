// Author: Connor Hay
using Moq;
using NovaChat.Controllers.ImportChat;
using NovaChat.Model.Dialog;

namespace NovaTest.Import;

public class ConvertStringToDialogTest
{
    [Fact]
    public void Convert()
    {
        // Arrange
        ConvertStringToDialog converter = new ConvertStringToDialog();
        string data = "{\"Prompt\":\"Hello\",\"Response\":\"Hi there!\"}";
        
        // Act
        DialogModel result = converter.Convert(data);

        // Assert
        Assert.Equal("Hello", result.Prompt);
        Assert.Equal("Hi there!", result.Response);
    }
}