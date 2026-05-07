using Microsoft.Extensions.AI;

namespace NovaTest
{
    internal class ChatSession
    {
        public string TabName { get; set; }

        public List<ChatMessage> History { get; set; } = new List<ChatMessage>();
        
    }

}