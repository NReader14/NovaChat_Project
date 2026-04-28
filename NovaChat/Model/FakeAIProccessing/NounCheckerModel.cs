using System.Text.Json;

namespace NovaChat.Model.FakeAIProccessing
{
    public class NounCheckerModel : ISetMessageProcessorModel
    {
        private readonly List<string> _nouns;

        public NounCheckerModel()
        {
            var noun_json = File.ReadAllText("noun_list.json");
            _nouns = JsonSerializer.Deserialize<List<string>>(noun_json)!;
        }

        public string? DetectKeyWord(string message)
        {
            var lower_message = message.ToLower();

            return _nouns.FirstOrDefault(word => lower_message.Contains(word));
        }
    }
}