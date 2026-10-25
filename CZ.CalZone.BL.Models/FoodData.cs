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
        //Both value and amount are the same, value is from the search result, wheras amount is from searching by fdcId.
        public float value { get; set; }
        public float amount { get; set; }
        public Nutrient nutrient { get; set; } = null!;  // Changed from List<Nutrient> to Nutrient
    }

    public class foods
    {
        public int fdcId { get; set; }
        public string description { get; set; } = null!;
        public string dataType { get; set; } = null!;
        public string foodCategory { get; set; } = null!;
        public string brandOwner { get; set; } = null!;
        public string brandName { get; set; } = null!;
        public string ingredients { get; set; } = null!;
        public double? servingSize { get; set; }

        public List<foodNutrients> foodNutrients { get; set; } = new List<foodNutrients>();
    }

    public class Nutrient
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Number { get; set; } = null!;
        public string unitName { get; set; } = null!;
    }
}
