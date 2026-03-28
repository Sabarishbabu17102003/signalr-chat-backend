using Signal.Interface;
using Signal.Models;

namespace Signal.Service
{
    public class ChatService : IChatService
    {
        private static List<ChatMessage> _messages = new();

        public Task SaveMessage(ChatMessage message)
        {
            _messages.Add(message);
            return Task.CompletedTask;
        }

        public List<ChatMessage> GetMessages()
        {
            return _messages;
        }
    }
}
