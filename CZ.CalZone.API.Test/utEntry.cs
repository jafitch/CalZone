namespace CZ.CalZone.API.Test
{
    [TestClass]
    public class utEntry : utBase<Entry>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await base.LoadTestAsync<Entry>(8); // Adjust expected count as needed
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            // Get existing Customer and Food IDs
            var customersResponse = await client.GetStringAsync("Customer");
            dynamic customersItems = (JArray)JsonConvert.DeserializeObject(customersResponse)!;
            List<Customer> customers = customersItems.ToObject<List<Customer>>();
            Guid customerId = customers.FirstOrDefault()?.Id ?? Guid.NewGuid();

            var foodResponse = await client.GetStringAsync("Food");
            dynamic foodItems = (JArray)JsonConvert.DeserializeObject(foodResponse)!;
            List<Food> foods = foodItems.ToObject<List<Food>>();
            Guid foodId = foods.FirstOrDefault()?.Id ?? Guid.NewGuid();

            // Adjust properties based on Entry model structure
            await base.InsertTestAsync<Entry>(new Entry
            {
                CustomerId = customerId,
                FoodId = foodId,
                Quantity = 1,
                Meal = "Breakfast",
                Date = DateTime.Now
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            // Adjust filter condition based on Entry model structure
            await base.DeleteTestAsync<Entry>(e => e.Meal == "Other");
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            // Adjust filter condition based on Entry model structure
            await base.LoadByIdTestAsync<Entry>(e => e.Meal == "Other");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            // Get the existing entry to retrieve its CustomerId and FoodId
            var existingEntries = await client.GetStringAsync("Entry");
            dynamic items = (JArray)JsonConvert.DeserializeObject(existingEntries)!;
            List<Entry> entries = items.ToObject<List<Entry>>();
            Entry existingEntry = entries.FirstOrDefault(e => e.Meal == "Other")!;

            // Adjust filter condition and properties based on Entry model structure
            await base.UpdateTestAsync<Entry>(e => e.Meal == "Other",
                                              new Entry
                                              {
                                                  CustomerId = existingEntry.CustomerId,
                                                  FoodId = existingEntry.FoodId,
                                                  Quantity = 2,
                                                  Meal = "Lunch",
                                                  Date = DateTime.Now
                                              });
        }
    }
}
