using System.Text.Json;

namespace NovaChat.Model.FakeAIProccessing
{
    public class NounCheckerModel : IFakeAIProcessingModel
    {
        private readonly List<string> _nouns;

        public NounCheckerModel()
        {
            _nouns = JSONRetriever.Load<List<string>>("jsons/noun_list.json");
        }

        public string? DetectKeyWord(string message)
        {
            try
            {
                var lower_message = message.ToLower();

                return _nouns.FirstOrDefault(word => lower_message.Contains(word));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DetectKeyWord failed: {ex.Message}");
                return null;
            }
        }
    }
}