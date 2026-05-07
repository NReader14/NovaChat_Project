using System.Text.RegularExpressions;
using NovaChat.Model.Interfaces;

namespace NovaChat.Model.FakeAIProccessing
{
    /// <summary>
    /// Class: PresetCheckerModel, checks against a set list of preset phrases for fake AI
    /// </summary>
    public class PresetCheckerModel : IFakeAIProcessingModel
    {
        private readonly List<(List<string> Trigger, string Response)> _messages = new()
        {
            // Preset Phrases + responces
            (new List<string> {"hi", "hello", "hey", "yo", "good morning", "good afternoon" }, "Hi! How are you doing today"),
            (new List<string> {"bye", "goodbye", "see you"}, "Bye! See you later"),
            (new List<string> {"how are you", "what's up"}, "I'm good thanks, how are you"),
            (new List<string> {"who are you", "what are you"}, "I'm Nova Chat, a friendly chat bot"),
            (new List<string> {"what do you do"}, "Respond to your message"),
            (new List<string> {"fish"}, "Fish :D 🐟"),
            (new List<string> {"jarvis","alexa", "siri", "chatgpt", "claude", "friday"}, "Who? I'm Nova Chat, I am faster, I am better, I am stronger"),
            (new List<string> {"genshin"}, "You play genshin impact?! Dettore, am I right"),
            (new List<string> {"gamezing"}, "Do you mean gaming"),
            (new List<string> {"pon pon"}, "Yes No Yes No Makura No"),
            (new List<string> {"thanks, thank you, merci, tanks, cheers"}, "You're very welcome user"),
             (new List<string> {"presettest"}, "test"),
        };

        public string? DetectKeyWord(string message)
        {
            var lower_message = message.ToLower();

            // Checks through the message for a detection of the key word
            foreach (var (triggers, response) in _messages)
            {
                if (triggers.Any(trigger => Regex.IsMatch(lower_message, $@"\b{Regex.Escape(trigger)}\b")))
                    return response;
            }

            return null;
        }
    }
}