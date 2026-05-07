// Author: Connor Hay
using Microsoft.AspNetCore.Components.Forms;
using Moq;
using NovaChat.Controllers.ImportChat;
using NovaChat.Controllers.Interfaces;
using NovaChat.Model.Chat;
using NovaChat.Model.Dialog;
using NovaChat.Model.Interfaces;

namespace NovaTest.Import;

public class ChatListViewModelTest
{
    [Fact]
    public async Task ImportChat()
    {
        // Arrange
        Mock<IBrowserFile> fileMock = new Mock<IBrowserFile>();
        fileMock.Setup(m => m.OpenReadStream()).Returns(new MemoryStream());
        Mock<IConverter<string,ChatModel>> converter =  new Mock<IConverter<string,ChatModel>>();
        Mock<IInsertService<ChatModel>> inserter = new Mock<IInsertService<ChatModel>>();
        Mock<IReadAllService<ChatModel>> reader = new Mock<IReadAllService<ChatModel>>();
        ChatListViewModel viewModel = new ChatListViewModel(inserter.Object, reader.Object, converter.Object);

        // Act
        await viewModel.ImportChat(fileMock.Object);

        // Assert
        inserter.Verify(m => m.Insert(It.IsAny<ChatModel>()), Times.Once);
        fileMock.Verify(m => m.OpenReadStream(), Times.Once);
        converter.Verify(m => m.Convert(It.IsAny<string>()), Times.Once);
    }
}