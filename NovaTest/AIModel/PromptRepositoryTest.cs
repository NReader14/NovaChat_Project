// Author: Connor Hay
using Moq;
using NovaChat.Model.Interfaces;
using NovaChat.Model.Repository;

namespace NovaTest.AIModel;

public class PromptRepositoryTest
{
    [Fact]
    public async Task SendPrompt()
    {
        // Arrange
        Mock<IAIService> aiServiceMock = new Mock<IAIService>();
        IAIService promptRespository = new PromptRepository(aiServiceMock.Object);

        // Act
        string result = await promptRespository.SendPrompt(It.IsAny<string>());

        // Assert
        aiServiceMock.Verify(service => service.SendPrompt(It.IsAny<string>()), Times.Once);
        Assert.NotEmpty(result);
    }
}