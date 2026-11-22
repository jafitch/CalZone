namespace CZ.CalZone.API.Test
{
    [TestClass]
    public class utFood : utBase<Food>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await base.LoadTestAsync<Food>(5); // Adjust expected count as needed
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            await base.InsertTestAsync<Food>(new Food
            {
                ProductBrand = "UtTestBrand",
                Description = "UtTestFood",
                Calories = 150,
                Protein = 10,
                Carbs = 20,
                Fats = 5,
                ServingSize = 100
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            await base.DeleteTestAsync<Food>(e => e.ProductBrand == "Other");
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<Food>(e => e.ProductBrand == "Other");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            await base.UpdateTestAsync<Food>(e => e.ProductBrand == "Other",
                                             new Food
                                             {
                                                 ProductBrand = "UpdatedBrand",
                                                 Description = "UpdatedFood",
                                                 Calories = 160,
                                                 Protein = 12,
                                                 Carbs = 22,
                                                 Fats = 6,
                                                 ServingSize = 110
                                             });
        }
    }
}
