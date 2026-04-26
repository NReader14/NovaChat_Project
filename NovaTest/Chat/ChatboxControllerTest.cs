using Moq;
using NovaChat.Controllers.Chat;
using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;
using NovaChat.Views.Components.Elements;

namespace NovaTest.Chat;

public class ChatboxControllerTest
{
    [Fact]
    public void OpenLanguageDialog()
    {
        // Arrange
        Mock<ITranslateService<LanguageEnum>> mockTranslateService = new Mock<ITranslateService<LanguageEnum>>();
        Mock<ChatboxView> mockChatboxView = new Mock<ChatboxView>();
        Mock<LanguageSelectDialogView> mockLanguageSelectDialogView = new Mock<LanguageSelectDialogView>();
        ChatboxController controller = new ChatboxController(It.IsAny<string>(), It.IsAny<string>(), mockTranslateService.Object, ChatboxState.Original, mockChatboxView.Object, mockLanguageSelectDialogView.Object);

        // Act
        controller.OpenLanguageDialog();

        // Assert
        // TODO: Dive further into this
    }
}