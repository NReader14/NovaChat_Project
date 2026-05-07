using NovaChat.Model.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NovaChat.Model.FakeAIProccessing
{
    public class FakeAIMessageRetrieverModel : IFakeAIRetrieverModel
    {
        private readonly Random _random = new Random();
        private readonly List<FakeAIMessage> _messages;

        public FakeAIMessageRetrieverModel()
        {

            _messages = JSONRetriever.Load<List<FakeAIMessage>>("Model\\FakeAIProccessing\\JSONs\\FakeMessages.json");
            Console.WriteLine(string.Join("\n", _messages.Select(m => $"{m.Id}: {m.Message}")));
        }

        public string retrieveMessage(int min, int max)
        {
            int messageValue = _random.Next(min, max + 1);
            return _messages.FirstOrDefault(m => m.Id == messageValue)?.Message ?? "I'm not sure what to say!";
        }
    }

    public class FakeAIMessage
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }
}