using System.Text.Json;

namespace NovaChat.Model.FakeAIProccessing
{
    public class InputFilterModel : ISetMessageProcessorModel
    {
        private readonly List<string>? _filtered;

        public InputFilterModel()
        {
            var filtered_json = File.ReadAllText("filtered_profantiy.json");
            _filtered = JsonSerializer.Deserialize<List<string>>(filtered_json);
        }

        public string? DetectKeyWord(string message)
        {
            var lower_message = message.ToLower();

            if (_filtered.Any(word => lower_message.Contains(word)))
                return "Filtered";

            return null;
        }
    }
}
