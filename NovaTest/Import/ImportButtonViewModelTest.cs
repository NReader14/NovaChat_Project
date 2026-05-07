// Author: Connor Hay
using Microsoft.AspNetCore.Components.Forms;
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
        Mock<IBrowserFile>  fileMock = new Mock<IBrowserFile>();
        Mock<IInsertService<DialogModel>> inserter = new Mock<IInsertService<DialogModel>>();
        ImportButtonViewModel viewModel = new ImportButtonViewModel(inserter.Object);

        // Act
        await viewModel.ImportChat(fileMock.Object);

        // Assert
        inserter.Verify(m => m.Insert(It.IsAny<DialogModel>()), Times.Once);
    }
}