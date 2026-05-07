// Author: Connor Hay
using Moq;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaTest.Chat;

public class DialogRepositoryTest
{
    [Fact]
    public async Task Insert()
    {
        // Arrange
        Mock<IConverter<DialogModel, Dictionary<string, object>>> converter = new Mock<IConverter<DialogModel, Dictionary<string, object>>>();
        Mock<IInsertService<Dictionary<string, object>>> inserter = new Mock<IInsertService<Dictionary<string, object>>>();
        IInsertService<DialogModel> repository = new DialogRepository(converter.Object, inserter.Object);

        // Act
        await repository.Insert(It.IsAny<DialogModel>());

        // Assert
        converter.Verify(x => x.Convert(It.IsAny<DialogModel>()), Times.Once);
        inserter.Verify(x => x.Insert(It.IsAny<Dictionary<string, object>>()), Times.Once);
    }
}