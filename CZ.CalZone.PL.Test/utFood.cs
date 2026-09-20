namespace CZ.CalZone.PL.Test
{
    [TestClass]
    public class utFood : utBase<tblFood>
    {
        [TestMethod]
        public void LoadTest()
        {
            Load(4);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblFood? entity = calc.tblFoods.FirstOrDefault(e => e.ProductBrand == "Chobani");
            Assert.IsNotNull(entity);
        }

        [TestMethod]
        public void InsertTest()
        {
            tblFood entity = new tblFood
            {
                Id = Guid.NewGuid(),
                ProductBrand = "Test Brand",
                Description = "Test Food",
                Calories = 200,
                Protein = 10,
                Carbs = 20,
                Fats = 5
            };

            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblFood entity = calc.tblFoods.First(e => e.ProductBrand == "Eggo");
            entity.Description = "Updated Food";
            entity.Calories = 300;

            int result = UpdateTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblFood entity = new tblFood
            {
                Id = Guid.NewGuid(),
                ProductBrand = "Delete Brand",
                Description = "Delete Food",
                Calories = 1,
                Protein = 1,
                Carbs = 1,
                Fats = 1
            };

            InsertTest(entity);
            int result = DeleteTest(entity);
            Assert.AreEqual(1, result);
        }
    }
}
