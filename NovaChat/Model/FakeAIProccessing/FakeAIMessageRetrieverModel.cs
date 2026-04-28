using NovaChat.Model.Interfaces;
using System.Text.Json;

namespace NovaChat.Model.FakeAIProccessing
{
    public class FakeAIMessageRetrieverModel : IFakeAIRetrieverModel
    {
        private readonly Random _random = new Random();
        private readonly List<FakeAIMessage> _messages;

        public FakeAIMessageRetrieverModel()
        {
            var json = File.ReadAllText("messages.json");
            _messages = JsonSerializer.Deserialize<List<FakeAIMessage>>(json)!;
        }

        public string retrieveMessage(int min, int max)
        {
            int messageValue = _random.Next(min, max + 1);
            return _messages.First(m => m.Id == messageValue).Message;
        }
    }

    public class FakeAIMessage
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}