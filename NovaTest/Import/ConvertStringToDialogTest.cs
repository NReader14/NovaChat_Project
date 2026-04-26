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
        
        // Act
        DialogModel result = converter.Convert(It.IsAny<String>());

        // Assert
    }
}