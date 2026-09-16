using System;
using System.Collections.Generic;
using System.Text;

namespace CZ.CalZone.PL.Test
{
        [TestClass]
        public class utCustomer
        {
            protected CalzoneEntities? cal;
            protected IDbContextTransaction? transaction;

            [TestInitialize]
            public void Initalize()
            {
                cal = new CalzoneEntities();
                transaction = cal.Database.BeginTransaction();
            }
            [TestCleanup]
            public void Cleanup()
            {
                transaction?.Rollback();
                cal = null;
            }
            [TestMethod]
            public void LoadTest()
            {
                //Designate the expected value
                int expected = 12;

                // Go get the entities
                // SELECT * FROM tblCustomer
                var entities = cal?.tblCustomers;
                int actual = entities.Count();

                // Ask a question using expected and actual
                Assert.AreEqual(expected, actual);

            }

            [TestMethod]
            public void LoadByIdTest()
            {
                var entity = dvd.tblCustomers.FirstOrDefault(e => e.Id == 2);
                Assert.IsNotNull(entity);
            }

            [TestMethod]
            public void InsertTest()
            {
                // Designate the expected value
                int expected = 1;

                // Create the row that is going to be inserted
                tblCustomer entity = new tblCustomer();

                // Set ALL properties
                entity.Id = -1;
                entity.FirstName = "Test";
                entity.LastName = "Test";
                entity.UserId = -1;
                entity.Address = "Test";
                entity.City = "Test";
                entity.State = "WI";
                entity.Zip = "Test";
                entity.Phone = "Test";
                dvd.tblCustomers.Add(entity);

                // Save the changes
                int actual = dvd.SaveChanges();

                // Assert stuff
                Assert.AreEqual(expected, actual);
                Assert.IsGreaterThan(0, actual);
                Assert.AreNotEqual(0, actual);
            }

            [TestMethod]
            public void UpdateTest()
            {
                // Designate the expected value
                int expected = 1;

                // Retrieve the row that is going to be updated
                // SELECT * FROM tblCustomers Where Id = 5
                tblCustomer entity = dvd.tblCustomers.Where(bob => bob.Id == 2).FirstOrDefault()!;

                // Set properties
                entity.FirstName = "Test";
                entity.LastName = "Test";
                entity.UserId = -1;
                entity.Address = "Test";
                entity.City = "Test";
                entity.State = "WI";
                entity.Zip = "Test";
                entity.Phone = "Test";

                // Save the changes
                int actual = cal.SaveChanges();

                // Assert stuff
                Assert.AreEqual(expected, actual);
                Assert.IsGreaterThan(0, actual);
                Assert.AreNotEqual(0, actual);
            }

            [TestMethod]
            public void DeleteTest()
            {
                // Designate the expected value
                int expected = 1;
                int actual = 0;

                // Retrieve the row that is going to be updated
                // SELECT * FROM tblStudent Where Id = 5
                tblCustomer entity = dvd.tblCustomers.Where(bob => bob.Id == 2).FirstOrDefault()!;

                if (entity != null)
                {
                    dvd.tblCustomers.Remove(entity);

                    // Save the changes
                    actual = dvd.SaveChanges();
                }

                // Assert stuff
                Assert.AreEqual(expected, actual);
                Assert.IsGreaterThan(0, actual);
                Assert.AreNotEqual(0, actual);
            }
        }
    }

}
