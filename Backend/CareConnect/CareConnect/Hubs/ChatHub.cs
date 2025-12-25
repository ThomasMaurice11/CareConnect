using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using CareConnect.Data;
using CareConnect.Models;

namespace CareConnect.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly ApplicationDbContext _context;

    public ChatHub(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task SendMessage(string receiverId, string message)
    {
        var userId = Context.UserIdentifier;
        if (string.IsNullOrEmpty(userId))
        {
            await Clients.Caller.SendAsync("Error", "User not authenticated");
            return;
        }

        var senderId = int.Parse(userId);
        var receiverIdInt = int.Parse(receiverId);

        // Validate: Only Patient-Doctor pairs can chat
        var sender = await _context.Users.FindAsync(senderId);
        var receiver = await _context.Users.FindAsync(receiverIdInt);

        if (sender == null || receiver == null)
        {
            await Clients.Caller.SendAsync("Error", "User not found");
            return;
        }

        if ((sender.Role == "Patient" && receiver.Role != "Doctor") ||
            (sender.Role == "Doctor" && receiver.Role != "Patient") ||
            sender.Role == "Admin")
        {
            await Clients.Caller.SendAsync("Error", "Chat is only allowed between Patients and Doctors");
            return;
        }

        // Save message to database
        var chatMessage = new ChatMessage
        {
            SenderId = senderId,
            ReceiverId = receiverIdInt,
            Message = message,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _context.ChatMessages.Add(chatMessage);
        await _context.SaveChangesAsync();

        // Create notification
        var notification = new Notification
        {
            UserId = receiverIdInt,
            Title = "New Message",
            Message = $"You have a new message from {sender.Role}",
            Type = NotificationType.NewMessage,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();

        // Send message to receiver
        await Clients.User(receiverId).SendAsync("ReceiveMessage", userId, message, DateTime.UtcNow);
        
        // Confirm to sender
        await Clients.Caller.SendAsync("MessageSent", receiverId, message, DateTime.UtcNow);
    }

    public async Task JoinChat(string userId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
    }

    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
        }
        await base.OnDisconnectedAsync(exception);
    }
}

