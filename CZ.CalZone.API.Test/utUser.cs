namespace CZ.CalZone.API.Test
{
    [TestClass]
    public class utUser : utBase<User>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
            await base.LoadTestAsync<User>(6);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
            await base.InsertTestAsync<User>(new User { Username = "UtTest", Password = "Test" });
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            await base.DeleteTestAsync<User>(e => e.Username == "Other");
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            await base.LoadByIdTestAsync<User>(e => e.Username == "Other");
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            await base.UpdateTestAsync<User>(e => e.Username == "Other",
                                                 new User { Username = "Test", Password = "Test" });

        }
    }
}
