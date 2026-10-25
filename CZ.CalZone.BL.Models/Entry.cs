namespace CZ.CalZone.BL.Models
{
    public class Entry
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid FoodId { get; set; }
        public int Quantity { get; set; }
        public string Meal { get; set; } = null!;
        public DateTime Date { get; set; }
        public Food? Food { get; set; } = null!;
    }
}
