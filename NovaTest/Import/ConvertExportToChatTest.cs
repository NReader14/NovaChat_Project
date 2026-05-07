// Author: Connor Hay
using NovaChat.Controllers.ImportChat;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;

namespace NovaTest.Import;

public class ConvertExportToChatTest
{
    [Fact]
    public void Convert()
    {
        // Arrange
        string data =
            "{\"dialogs\":[{\"Prompt\":\"Hello\",\"Response\":\"Hi there!\"},{\"Prompt\":\"How are you?\",\"Response\":\"I'm doing well, thank you!\"}]}";
        IConverter<string, ChatModel> converter = new ConvertExportToChat();

        // Act
        ChatModel result = converter.Convert(data);

        // Assert
        Assert.NotEmpty(result.Dialogs);
    }
}