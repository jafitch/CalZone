namespace CZ.CalZone.BL.Test
{
    [TestClass]
    public class utEntry : utBase<tblEntry>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<Entry> entrys = await new EntryManager(options, logger).LoadAsync();
            int expected = 7;
            Assert.AreEqual(expected, entrys.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            Entry entry = new Entry
            { 
                CustomerId = (await new CustomerManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                FoodId = (await new FoodManager(options, logger).LoadAsync()).FirstOrDefault()!.Id,
                Quantity = 1,
                Meal = "Breakfast",
                Date = DateTime.Now
            };

            Guid result = await new EntryManager(options, logger).InsertAsync(entry, true);
            Assert.AreNotEqual(result, Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Entry entry = (await new EntryManager(options, logger).LoadAsync()).FirstOrDefault()!;
            entry.Meal = "Blah blah";
            Assert.IsTrue(new EntryManager(options, logger).UpdateAsync(entry, true).Result > 0);
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            Entry entry = (await new EntryManager(options, logger).LoadAsync()).FirstOrDefault(x => x.Meal=="Other")!;
            Assert.IsTrue(new EntryManager(options, logger).DeleteAsync(entry.Id, true).Result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Entry entry = (await new EntryManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new EntryManager(options, logger).LoadByIdAsync(entry.Id).Result.Id, entry.Id);
        }


    }
}
