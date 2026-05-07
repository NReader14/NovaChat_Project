// Author: Connor Hay
using Moq;
using NovaChat.Model.Enums;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Repository;

namespace NovaTest.Translate;

public class TranslateRepositoryTest
{
    [Fact]
    public async Task Translate()
    {
        // Arrange
        Mock<IAIService> mockAIService = new Mock<IAIService>();
        ITranslateService<LanguageEnum> translateRepository = new TranslateRepository(mockAIService.Object);

        // Act
        string result = await translateRepository.Translate(It.IsAny<string>(), It.IsAny<LanguageEnum>());

        // Assert
        mockAIService.Verify(m => m.SendPrompt(It.IsAny<string>()), Times.Once);
        Assert.NotEmpty(result);
    }
}