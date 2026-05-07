// Author: Connor Hay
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
        DialogModel dialog = new DialogModel("Hello", "World");
        
        // Act
        Dictionary<string, object> result = converter.Convert(dialog);

        // Assert
        Assert.Contains("prompt", result.Keys);
        Assert.Contains("response", result.Keys);
    }
}