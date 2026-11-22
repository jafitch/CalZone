using Microsoft.Extensions.Configuration.UserSecrets;

namespace CZ.CalZone.API.Test
{
    [TestClass]
    public class utCustomer : utBase<Customer>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await base.LoadTestAsync<Customer>(5); // Adjust expected count as needed
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            await base.InsertTestAsync<Customer>(new Customer
            {
                FirstName = "UtTest",
                LastName = "Customer",
                Email = "uttest@example.com",
                Phone = "555-0100",
                Weight = 180,
                Height = 70,
                Gender = "male",
                Birthdate = new DateTime(1990, 1, 1),
                ActivityLevel = 2,
                WeightGoal = 1,
                UserId = Guid.NewGuid()
            });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            await base.DeleteTestAsync<Customer>(e => e.FirstName == "Other");
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<Customer>(e => e.FirstName == "Other");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            // Get the existing customer to retrieve its UserId
            var existingCustomers = await client.GetStringAsync("Customer");
            dynamic items = (JArray)JsonConvert.DeserializeObject(existingCustomers)!;
            List<Customer> customers = items.ToObject<List<Customer>>();
            Customer existingCustomer = customers.FirstOrDefault(e => e.FirstName == "Other")!;
            
            await base.UpdateTestAsync<Customer>(e => e.FirstName == "Other",
                                                 new Customer
                                                 {
                                                     FirstName = "Updated",
                                                     LastName = "Customer",
                                                     Email = "uttest@example.com",
                                                     Phone = "555-0101",
                                                     Weight = 175,
                                                     Height = 70,
                                                     Gender = "male",
                                                     Birthdate = new DateTime(1990, 1, 1),
                                                     ActivityLevel = 3,
                                                     WeightGoal = 1,
                                                     UserId = existingCustomer.UserId
                                                 });
        }
    }
}