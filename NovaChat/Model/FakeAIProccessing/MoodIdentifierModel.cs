using System.Text.RegularExpressions;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.FakeAIProccessing
{
    public class MoodIdentifierModel : IFakeAIProcessingModel
    {
        private readonly List<(List<string> Trigger, string Mood)> _moods = new()
        {
            // Mood detection words with mood
            (new List<string> { "happy", "great", "good", "brilliant", "fantastic", "amazing", "love", "excited", "thrilled", "wonderful", "awesome", "pleased", "glad", "cheerful", "delighted", "joyful", "over the moon", "chuffed", "ecstatic", "lovely" }, "happy"),
            (new List<string> { "angry", "annoyed", "frustrated", "furious", "mad", "hate", "livid", "fuming", "fed up", "sick of", "can't stand", "irritated", "wound up", "agitated", "rage", "irate", "pissed off" }, "angry"),
            (new List<string> { "sad", "unhappy", "upset", "down", "depressed", "miserable", "heartbroken", "lonely", "gutted", "devastated", "crying", "tearful", "hopeless", "horrible", "awful", "terrible", "not okay", "struggling" }, "sad"),
            (new List<string> { "confused", "lost", "unsure", "don't understand", "what do you mean", "don't get it", "makes no sense", "no idea", "clueless", "baffled", "puzzled", "not sure", "unclear", "huh", "what", "eh" }, "confused"),
        };

        public string? DetectKeyWord(string message)
        {
            var lower_message = message.ToLower();

            // Checks for each of the mood words against the messgae
            foreach (var (triggers, mood) in _moods)
            {
                // checks a word in the message meets the trigger in \b boundary
                if (triggers.Any(trigger => Regex.IsMatch(lower_message, $@"\b{Regex.Escape(trigger)}\b")))
                {
                    return mood;
                }
            }

            return null;
        }
    }
}