namespace Bookify.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? BusinessId { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}