namespace CareConnect.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Patient, Doctor, Admin
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public List<Notification> Notifications { get; set; } = new();
    public List<ChatMessage> SentMessages { get; set; } = new();
    public List<ChatMessage> ReceivedMessages { get; set; } = new();
}

