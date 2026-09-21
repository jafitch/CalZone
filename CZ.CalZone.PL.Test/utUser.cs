namespace CZ.CalZone.PL.Test
{
    [TestClass]
    public class utUser : utBase<tblUser>
    {
        [TestMethod]
        public void LoadTest()
        {
            Load(5);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            tblUser? entity = calc.tblUsers.FirstOrDefault(e => e.Username == "bfoote");
            Assert.IsNotNull(entity);
        }

        [TestMethod]
        public void InsertTest()
        {
            tblUser entity = new tblUser
            {
                Id = Guid.NewGuid(),
                Username = "testuser",
                Password = "TestSecret"
            };

            int result = InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblUser entity = calc.tblUsers.First(e => e.Username == "smarin");
            entity.Password = "UpdatedSecret";

            int result = UpdateTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblUser entity = calc.tblUsers.First(e => e.Username == "Other");

            int result = DeleteTest(entity);
            Assert.AreEqual(1, result);
        }
    }
}
