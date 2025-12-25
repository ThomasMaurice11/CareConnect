using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CareConnect.Data;
using CareConnect.DTOs.Shared;
using CareConnect.Models;

namespace CareConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ChatController(ApplicationDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    private string GetCurrentUserRole()
    {
        return User.FindFirst("Role")?.Value ?? string.Empty;
    }

    [HttpGet("history/{otherUserId}")]
    public async Task<IActionResult> GetChatHistory(int otherUserId)
    {
        var currentUserId = GetCurrentUserId();
        var currentUserRole = GetCurrentUserRole();

        // Get other user
        var otherUser = await _context.Users
            .Include(u => u.Patient)
            .Include(u => u.Doctor)
            .FirstOrDefaultAsync(u => u.Id == otherUserId);

        if (otherUser == null)
        {
            return NotFound("User not found.");
        }

        // Validate: Only Patient-Doctor pairs can chat
        var otherUserRole = otherUser.Role;
        if ((currentUserRole == "Patient" && otherUserRole != "Doctor") ||
            (currentUserRole == "Doctor" && otherUserRole != "Patient") ||
            (currentUserRole == "Admin"))
        {
            return Forbid("Chat is only allowed between Patients and Doctors.");
        }

        var messages = await _context.ChatMessages
            .Include(m => m.Sender)
            .ThenInclude(s => s.Patient)
            .Include(m => m.Sender)
            .ThenInclude(s => s.Doctor)
            .Include(m => m.Receiver)
            .ThenInclude(r => r.Patient)
            .Include(m => m.Receiver)
            .ThenInclude(r => r.Doctor)
            .Where(m => (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
                       (m.SenderId == otherUserId && m.ReceiverId == currentUserId))
            .OrderBy(m => m.SentAt)
            .Select(m => new ChatMessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                SenderName = m.Sender.Role == "Patient" ? 
                    $"{m.Sender.Patient!.FirstName} {m.Sender.Patient.LastName}" :
                    $"Dr. {m.Sender.Doctor!.FirstName} {m.Sender.Doctor.LastName}",
                SenderRole = m.Sender.Role,
                ReceiverId = m.ReceiverId,
                ReceiverName = m.Receiver.Role == "Patient" ?
                    $"{m.Receiver.Patient!.FirstName} {m.Receiver.Patient.LastName}" :
                    $"Dr. {m.Receiver.Doctor!.FirstName} {m.Receiver.Doctor.LastName}",
                ReceiverRole = m.Receiver.Role,
                Message = m.Message,
                SentAt = m.SentAt,
                IsRead = m.IsRead
            })
            .ToListAsync();

        // Mark messages as read
        var unreadMessages = await _context.ChatMessages
            .Where(m => m.ReceiverId == currentUserId && 
                       m.SenderId == otherUserId && 
                       !m.IsRead)
            .ToListAsync();

        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
        }
        await _context.SaveChangesAsync();

        return Ok(messages);
    }

    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations()
    {
        var currentUserId = GetCurrentUserId();
        var currentUserRole = GetCurrentUserRole();

        // Get all unique conversation partners
        var conversationPartners = await _context.ChatMessages
            .Where(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId)
            .Select(m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId)
            .Distinct()
            .ToListAsync();

        var conversations = new List<ConversationDto>();

        foreach (var partnerId in conversationPartners)
        {
            var partner = await _context.Users
                .Include(u => u.Patient)
                .Include(u => u.Doctor)
                .FirstOrDefaultAsync(u => u.Id == partnerId);

            if (partner == null) continue;

            // Validate: Only Patient-Doctor pairs
            var partnerRole = partner.Role;
            if ((currentUserRole == "Patient" && partnerRole != "Doctor") ||
                (currentUserRole == "Doctor" && partnerRole != "Patient"))
            {
                continue;
            }

            var lastMessage = await _context.ChatMessages
                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == partnerId) ||
                           (m.SenderId == partnerId && m.ReceiverId == currentUserId))
                .OrderByDescending(m => m.SentAt)
                .FirstOrDefaultAsync();

            var unreadCount = await _context.ChatMessages
                .CountAsync(m => m.SenderId == partnerId &&
                               m.ReceiverId == currentUserId &&
                               !m.IsRead);

            conversations.Add(new ConversationDto
            {
                OtherUserId = partnerId,
                OtherUserName = partner.Role == "Patient" ?
                    $"{partner.Patient!.FirstName} {partner.Patient.LastName}" :
                    $"Dr. {partner.Doctor!.FirstName} {partner.Doctor.LastName}",
                OtherUserRole = partner.Role,
                LastMessage = lastMessage?.Message,
                LastMessageTime = lastMessage?.SentAt,
                UnreadCount = unreadCount
            });
        }

        return Ok(conversations.OrderByDescending(c => c.LastMessageTime));
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var currentUserId = GetCurrentUserId();
        var currentUserRole = GetCurrentUserRole();

        // Get receiver
        var receiver = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == dto.ReceiverId);

        if (receiver == null)
        {
            return NotFound("Receiver not found.");
        }

        // Validate: Only Patient-Doctor pairs can chat
        var receiverRole = receiver.Role;
        if ((currentUserRole == "Patient" && receiverRole != "Doctor") ||
            (currentUserRole == "Doctor" && receiverRole != "Patient") ||
            (currentUserRole == "Admin"))
        {
            return Forbid("Chat is only allowed between Patients and Doctors.");
        }

        var message = new ChatMessage
        {
            SenderId = currentUserId,
            ReceiverId = dto.ReceiverId,
            Message = dto.Message,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _context.ChatMessages.Add(message);
        await _context.SaveChangesAsync();

        // Create notification
        await CreateNotificationAsync(dto.ReceiverId, "New Message",
            $"You have a new message from {currentUserRole}",
            NotificationType.NewMessage);

        return Ok(new { message = "Message sent successfully.", id = message.Id });
    }

    private async Task CreateNotificationAsync(int userId, string title, string message, NotificationType type)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }
}

