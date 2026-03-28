using Microsoft.AspNetCore.SignalR;
using Signal.Interface;
using Signal.Models;

namespace Signal.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task SendMessage(string user, string message)
        {
            var chat = new ChatMessage
            {
                User = user,
                Message = message,
                Time = DateTime.Now
            };

            await _chatService.SaveMessage(chat);

            await Clients.All.SendAsync(
                "ReceiveMessage",
                chat.User,
                chat.Message,
                chat.Time.ToString("HH:mm")
            );
        }
    }
}