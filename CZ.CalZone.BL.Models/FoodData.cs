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

        public List<foods> foods { get; set; } = new List<foods>();

    }

    public class foodNutrients
    {
        public int nutrientId { get; set; }
        public string nutrientName { get; set; } = null!;
        public string nutrientNumber { get; set; } = null!;
        public string unitName { get; set; } = null!;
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
