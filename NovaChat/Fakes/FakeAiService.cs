/* Author: Connor Hay */

using NovaChat.Model.FakeAIProccessing;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

// Fake AI Service
public class FakeAiService : IAIService
{
    public async Task<string> SendPrompt(string input)
    {
        // Calls Nathan's fake response system
        try
        {
            IFakeAIProcessingModel processingModel = new FakeAIProccessingModel(
                new InputFilterModel(), new MoodIdentifierModel(), new NounCheckerModel(), new PresetCheckerModel(),
                new FakeAICalculationModel(), new FakeAIMessageRetrieverModel()
            );
            string? message = processingModel.DetectKeyWord(input);
            if(message == string.Empty)
            {
                return ("Do you know the muffin man?");
            }
            return message;
        }
        catch (Exception e)
        {
            // Returns the below text if there's an issue with the above fake response system
            return "They're taking the Hobbits to Isengard!";
        }
        
    }
}