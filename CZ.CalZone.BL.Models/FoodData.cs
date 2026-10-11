namespace CZ.CalZone.BL.Models
{
    public class FoodData
    {
        public string totalHits { get; set; } = null!;
        public List<foods> foods { get; set; } = new List<foods>();

    }

    public class foodNutrients
    {
        public int nutrientId { get; set; }
        public string nutrientName { get; set; } = null!;
        public string nutrientNumber { get; set; } = null!;
        public string unitName { get; set; } = null!;
        public float value { get; set; }
    }

    public class foods
    {
        public int fdcId { get; set; }
        public string description { get; set; } = null!;
        public string dataType { get; set; } = null!;
        public string foodCategory { get; set; } = null!;
        public string brandOwner { get; set; } = null!;
        public string ingredients { get; set; } = null!;

        public List<foodNutrients> foodNutrients { get; set; } = new List<foodNutrients>();
    }
}
