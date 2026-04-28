using Moq;
using NovaChat.Controllers.ImportChat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaTest.Import;

public class ImportButtonControllerTest
{
    [Fact]
    public async Task ImportChat()
    {
        // Arrange
        Mock<IInsertService<DialogModel>> inserter = new Mock<IInsertService<DialogModel>>();
        ImportButtonController controller = new ImportButtonController(inserter.Object);

        // Act
        await controller.ImportChat();

        // Assert
        inserter.Verify(m => m.Insert(It.IsAny<DialogModel>()), Times.Once);
    }
}