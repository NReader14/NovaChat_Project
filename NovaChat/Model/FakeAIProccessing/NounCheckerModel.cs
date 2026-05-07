using System.Text.Json;
using System.Text.RegularExpressions;

namespace NovaChat.Model.FakeAIProccessing
{
    public class NounCheckerModel : IFakeAIProcessingModel
    {
        private readonly List<string> _nouns;

        public NounCheckerModel()
        {
            _nouns = JSONRetriever.Load<List<string>>("Model\\FakeAIProccessing\\JSONs\\noun_list.json");
        }

        public string? DetectKeyWord(string message)
        {
            try
            {
                var lower_message = message.ToLower();

                // Checks if there is a noun or if there is a plural of it (ending in s)
                foreach (var word in _nouns)
                {
                    if (Regex.IsMatch(lower_message, $@"\b{Regex.Escape(word)}s\b"))
                        return word + "s";
                    if (Regex.IsMatch(lower_message, $@"\b{Regex.Escape(word)}\b"))
                        return word;
                }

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