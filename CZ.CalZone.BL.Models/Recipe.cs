namespace CZ.CalZone.BL.Models
{
    public class Recipe
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public User? User { get; set; }
    }
}
