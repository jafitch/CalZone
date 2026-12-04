using System.ComponentModel;

namespace CZ.CalZone.BL.Models
{
    public class Recipe
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Category { get; set; }
        public string Url { get; set; } = string.Empty;
        public User? User { get; set; }
        [DisplayName("Category")]
        public string RecipeCategory
        {
            get
            {
                string categoryName = Category switch
                {
                    1 => "Breakfast",
                    2 => "Lunch",
                    3 => "Dinner",
                    4 => "Appetizers/ Snacks",
                    5 => "Side Dishes",
                    6 => "Desserts",
                    7 => "Drinks",
                    8 => "Baking/Breads",
                    9 => "Other",
                    _ => "Unknown"
                };
                return categoryName;
            }
        }
    }
}
