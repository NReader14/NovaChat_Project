namespace NovaChat.Model.FakeAIProccessing
{
    public class PresetCheckerModel : IFakeAIProcessingModel
   {
        private readonly List<(List<string> Trigger, string Response)> _messages = new()
        {
            // List of multiple pre-set phrases to respond to the user 
            (new List<string> {"hi", "hello", "hey", "yo", "good morning", "good afternoon" }, "Hello there"),
            (new List<string> {"bye", "goodbye", "see you"}, "Bye! See you later"),
            (new List<string> {"how are you", "what's up"}, "I'm good thanks, how are you"),
            (new List<string> {"who are you", "what are you"}, "I'm Nova Chat, a friendly chat bot"),
            (new List<string> {"what do you do"}, "Respond to your message"),
            (new List<string> {"fish"}, "Fish :D"),
            (new List<string> {"jarvis","alexa", "siri", "chatgpt", "claude", "friday"}, "I am Nova Chat, I am better"),
            (new List<string> {"genshin"}, "I love genshin impact"),
            (new List<string> {"gamezing"}, "Do you mean gaming"),
            (new List<string> {"pon pon"}, "Yes No Yes No Makura No"),
        };
        public string? DetectKeyWord(string message)
        {
            var lower_message = message.ToLower();

            foreach (var (triggers, response) in _messages)
            {
                if(triggers.Any(trigger => lower_message.Contains(trigger)))
                    return response;
            }

            return null;
        }
    }
}
