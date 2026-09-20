namespace CZ.CalZone.PL.Test
{
    [TestClass]
    public class utCustomer : utBase<tblCustomer>
    {
        [TestMethod]
        public void LoadTest()
        {
            Load(4);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblCustomer? entity = calc.tblCustomers.FirstOrDefault(e => e.FirstName == "Steve");
            Assert.IsNotNull(entity);
        }

        [TestMethod]
        public void InsertTest()
        {
            tblUser user = calc.tblUsers.First();

            tblCustomer entity = new tblCustomer
            {
                Id = Guid.NewGuid(),
                FirstName = "Test",
                LastName = "Customer",
                Weight = 175,
                Height = 70,
                Birthdate = new DateTime(1992, 4, 12),
                Email = "test.customer@example.com",
                Phone = "9205551212",
                ActivityLevel = 2,
                UserId = user.Id
            };

            int actual = InsertTest(entity);
            Assert.AreEqual(1, actual);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblCustomer entity = calc.tblCustomers.First(e => e.FirstName == "Steve");
            entity.FirstName = "Updated";
            entity.LastName = "Customer";
            entity.Email = "updated.customer@example.com";

            int actual = UpdateTest(entity);
            Assert.AreEqual(1, actual);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblCustomer entity = calc.tblCustomers.First(e => e.FirstName == "Other");

            int actual = DeleteTest(entity);
            Assert.AreEqual(1, actual);
        }
    }
}
