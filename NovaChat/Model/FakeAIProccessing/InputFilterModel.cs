using System.Text.Json;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.FakeAIProccessing
{
    public class InputFilterModel : IFakeAIProcessingModel
    {
        private readonly List<string>? _filtered;

        public InputFilterModel()
        {
            _filtered = JSONRetriever.Load<List<string>>("Model\\FakeAIProccessing\\JSONs\\filtered_profantiy.json");
        }

        public string? DetectKeyWord(string message)
        {
            try
            {
                var lower_message = message.ToLower();

                if (_filtered.Any(word => lower_message.Contains(word)))
                    return "Filtered";

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DetectKeyWord failed: {ex.Message}");
                return null;
            }
        }
    }
}