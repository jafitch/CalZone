namespace CZ.CalZone.BL.Test
{
    [TestClass]
    public class utCustomer : utBase<tblCustomer>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<Customer> customers = await new CustomerManager(options, logger).LoadAsync();
            int expected = 4;
            Assert.AreEqual(expected, customers.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            Customer customer = new Customer
            {
                FirstName = "XXXXX",
                LastName = "XXXXX",
                Birthdate = DateTime.Now,
                Height = 72,
                Weight = 200,
                ActivityLevel = 2,
                Email="XXXX@XX.COM",
                Phone = "XXX-XXX-XXXX",
                UserId = (await new UserManager(options, logger).LoadAsync()).FirstOrDefault()!.Id
            };

            Guid result = await new CustomerManager(options, logger).InsertAsync(customer, true);
            Assert.AreNotEqual(result, Guid.Empty);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Customer customer = (await new CustomerManager(options, logger).LoadAsync()).FirstOrDefault()!;
            customer.FirstName = "Blah blah";
            Assert.IsTrue(new CustomerManager(options, logger).UpdateAsync(customer, true).Result > 0);
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            Customer customer = (await new CustomerManager(options, logger).LoadAsync()).FirstOrDefault(x => x.LastName == "Other")!;
            Assert.IsTrue(new CustomerManager(options, logger).DeleteAsync(customer.Id, true).Result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Customer customer = (await new CustomerManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new CustomerManager(options, logger).LoadByIdAsync(customer.Id).Result.Id, customer.Id);
        }


    }
}
