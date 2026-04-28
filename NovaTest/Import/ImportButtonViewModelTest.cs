using Moq;
using NovaChat.Controllers.ImportChat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaTest.Import;

public class ImportButtonViewModelTest
{
    [Fact]
    public async Task ImportChat()
    {
        // Arrange
        Mock<IInsertService<DialogModel>> inserter = new Mock<IInsertService<DialogModel>>();
        ImportButtonViewModel viewModel = new ImportButtonViewModel(inserter.Object);

        // Act
        await viewModel.ImportChat();

        // Assert
        inserter.Verify(m => m.Insert(It.IsAny<DialogModel>()), Times.Once);
    }
}