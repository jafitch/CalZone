namespace CZ.CalZone.BL.Test
{
    [TestClass]
    public class utUser : utBase<tblUser>
    {
        [TestMethod]
        public async Task LoginSuccessTest()
        { 
            Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "admin", Password = "admin" }));
        }

        [TestMethod]
        public async Task LoginFailTestNoUsername()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "", Password = "admin" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoginFailTestBadPassword()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "admin", Password = "birch" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoginFailTestBadUsername()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "admin1", Password = "maple" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoginFailTestNoPassword()
        {
            try
            {
                Assert.IsTrue(await new UserManager(options, logger).Login(new User { Username = "bfoote", Password = "" }));
            }
            catch (LoginFailureException)
            {
                Assert.IsTrue(true);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        public async Task LoadTest()
        {
            Assert.AreEqual(5, (await new UserManager(options, logger).LoadAsync()).Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            User user = new User()
            {
                Username = "Test",
                Password = "Test"
            };

            Guid results = await new UserManager(options, logger).InsertAsync(user, true);
            Assert.AreNotEqual(Guid.Empty, results);
        }

    }
}
