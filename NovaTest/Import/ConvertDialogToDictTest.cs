using Moq;
using NovaChat.Controllers.ImportChat;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;

namespace NovaTest.Import;

public class ConvertDialogToDictTest
{
    [Fact]
    public void Convert()
    {
        // Arrange
        IConverter<DialogModel, Dictionary<string, object>> converter = new ConvertDialogToDict();
        
        // Act
        converter.Convert(It.IsAny<DialogModel>());

        // Assert
    }
}