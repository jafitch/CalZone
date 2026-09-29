namespace CZ.CalZone.BL.Models
{
    public class FoodData
    {
        public Guid Id { get; set; }
        public string ProductBrand { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int Calories { get; set; }
        public int Protein { get; set; }
        public int Carbs { get; set; }
        public int Fats { get; set; }
        public int ServingSize { get; set; }
        public string ServingSizeUnit { get; set; } = null!;
        public int nutrientId { get; set; }
        public int nutrientValue { get; set; }
        public string nutrientUnit { get; set; } = null!;

    }
}
