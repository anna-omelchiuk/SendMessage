namespace SendMessage.Models
{
    public class Letter
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Email { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime DeliverAt { get; set; }
        public bool IsSent { get; set; }
    }
}
