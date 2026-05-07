// Author: Connor Hay
using Moq;
using NovaChat.Controllers.Chat;
using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;
using NovaChat.Views.Components.Elements;

namespace NovaTest.Chat;

public class ChatboxViewModelTest
{
    [Fact]
    public void OpenLanguageDialog()
    {
        // Arrange
        Mock<ITranslateService<LanguageEnum>> mockTranslateService = new Mock<ITranslateService<LanguageEnum>>();
        Mock<ChatboxView> mockChatboxView = new Mock<ChatboxView>();
        Mock<LanguageSelectDialogView> mockLanguageSelectDialogView = new Mock<LanguageSelectDialogView>();
        ChatboxViewModel viewModel = new ChatboxViewModel(It.IsAny<string>(), It.IsAny<string>(), mockTranslateService.Object, ChatboxState.Original, mockChatboxView.Object, mockLanguageSelectDialogView.Object);

        // Act
        viewModel.OpenLanguageDialog();

        // Assert
        // TODO: Dive further into this
    }
}