using Signal.Models;

namespace Signal.Interface
{
    public interface IChatService
    {
        Task SaveMessage(ChatMessage message);
        List<ChatMessage> GetMessages();
    }
}
