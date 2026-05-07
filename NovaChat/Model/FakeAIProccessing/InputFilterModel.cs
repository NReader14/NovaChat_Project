using NovaChat.Model.Interfaces;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace NovaChat.Model.FakeAIProccessing
{
    public class InputFilterModel : IFakeAIProcessingModel
    {
        private readonly List<string>? _filtered;

        public InputFilterModel()
        {
            // Retrieves list of filtered words
            _filtered = JSONRetriever.Load<List<string>>("Model\\FakeAIProccessing\\JSONs\\filtered_profantiy.json");
        }

        public string? DetectKeyWord(string message)
        {
            try
            {
                var lower_message = message.ToLower();

                // Checks the message for any filtered word
                if (_filtered.Any(word => Regex.IsMatch(lower_message, $@"\b{Regex.Escape(word)}\b")))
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