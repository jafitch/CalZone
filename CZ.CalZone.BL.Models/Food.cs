namespace CZ.CalZone.BL.Models
{
    public class Food
    {
        public Guid Id { get; set; }
        public string ProductBrand { get; set; } = null!;
        public string Description { get; set; } = null!;
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fats { get; set; }
        public double? ServingSize { get; set; }
    }
}
