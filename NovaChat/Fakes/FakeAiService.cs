/* Author: Connor Hay and Nathan Reader */

using NovaChat.Model.FakeAIProccessing;
using NovaChat.Model.Interfaces;

namespace NovaChat.Fakes;

public class FakeAiService : IAIService
{
    public async Task<string> SendPrompt(string input)
    {
        try
        {
            IFakeAIProcessingModel processingModel = new FakeAIProccessingModel(
                new InputFilterModel(), new MoodIdentifierModel(), new NounCheckerModel(), new PresetCheckerModel(),
                new FakeAICalculationModel(), new FakeAIMessageRetrieverModel()
            );
            return processingModel.DetectKeyWord(input) ?? "Do you know the muffin man?";
        }
        catch (Exception)
        {
            return "They're taking the Hobbits to Isengard!";
        }
        
    }
}