namespace CZ.CalZone.BL.Test
{
    [TestClass]
    public class utFood : utBase<tblFood>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<Food> foods = await new FoodManager(options, logger).LoadAsync();
            int expected = 5;
            Assert.IsTrue(expected <= foods.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            Food food = new Food
            {
                ProductBrand = "Test Brand",
                Description = "Test Description",
                Calories = 100,
                Protein = 10,
                Fats = 5,
                Carbs = 20
            };

            Guid result = await new FoodManager(options, logger).InsertAsync(food, true);
            Assert.AreNotEqual(result, Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Food food = (await new FoodManager(options, logger).LoadAsync()).FirstOrDefault()!;
            food.Description = "Blah blah";
            Assert.IsTrue(new FoodManager(options, logger).UpdateAsync(food, true).Result > 0);
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            Food food = (await new FoodManager(options, logger).LoadAsync()).FirstOrDefault(x => x.ProductBrand=="Other")!;
            Assert.IsTrue(new FoodManager(options, logger).DeleteAsync(food.Id, true).Result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Food food = (await new FoodManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new FoodManager(options, logger).LoadByIdAsync(food.Id).Result.Id, food.Id);
        }


    }
}
