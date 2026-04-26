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
        Mock<IInsertService<DialogModel>> inserter = new Mock<IInsertService<DialogModel>>();
        IInsertService<DialogModel> repository = new DialogRepository(converter.Object, inserter.Object);

        // Act
        await repository.Insert(It.IsAny<DialogModel>());

        // Assert
        converter.Verify(x => x.Convert(It.IsAny<DialogModel>()), Times.Once);
        inserter.Verify(x => x.Insert(It.IsAny<DialogModel>()), Times.Once);
    }
}