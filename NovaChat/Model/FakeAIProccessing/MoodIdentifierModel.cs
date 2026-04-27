namespace NovaChat.Model.FakeAIProccessing
{
    public class MoodIdentifierModel : ISetMessageProcessorModel
    {
        private readonly List<(List<string> Trigger, string Mood)> _messages = new()
        {
            (new List<string> { "happy", "great", "good", "brilliant", "fantastic", "amazing" }, "happy"),
            (new List<string> { "angry", "annoyed", "frustrated", "furious", "mad" }, "angry"),
            (new List<string> { "sad", "unhappy", "upset", "down", "depressed", "miserable" }, "sad"),
            (new List<string> { "confused", "lost", "unsure", "don't understand", "what do you mean" }, "confused"),
        };
        public string? DetectKeyWord(string message)
        {
            var lower_message = message.ToLower();

            foreach (var (triggers, mood) in _messages)
            {
                if (triggers.Any(trigger => lower_message.Contains(trigger)))
                    return mood;
            }

            return null;
        }
    }
}
