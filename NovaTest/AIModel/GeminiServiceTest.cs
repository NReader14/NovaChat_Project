// Author: Connor Hay
using Moq;
using NovaChat.Model.Gemini;
using NovaChat.Model.Interfaces;

namespace NovaTest.AIModel;

public class GeminiServiceTest
{
    [Fact]
    public async Task SendPrompt()
    {
        // Arrange
        IAIService geminiService = new GeminiService();

        // Act
        string result = await geminiService.SendPrompt(It.IsAny<string>());

        // Assert
        Assert.NotEmpty(result);
    }
}