using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Testing.Platform.Configurations;
using System;
using System.Collections.Generic;
using System.Text;

namespace CZ.CalZone.PL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        public required CalZoneEntities calc;
        protected IDbContextTransaction? transaction;

        private IConfigurationRoot configuration;
        private DbContextOptions<CalZoneEntities> options;

        protected utBase()
        {

            // Get the database options from the appsettings.json file
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();
            options = new DbContextOptionsBuilder<DVDCentralEntities>()
                .UseSqlServer(configuration.GetConnectionString("DVDCentralConnection"))
                .UseLazyLoadingProxies()
                .Options;

            calc = new CalZoneEntities(options);

        }

        public List<T> LoadTest()
        {
            return calc.Set<T>().ToList();
        }

        public int InsertTest(T entity)
        {
            calc.Set<T>().Add(entity);
            return calc.SaveChanges();
        }

        public int UpdateTest(T entity)
        {
            calc.Entry(entity).State = EntityState.Modified;
            return calc.SaveChanges();
        }

        public int DeleteTest(T entity)
        {
            calc.Set<T>().Remove(entity);
            return calc.SaveChanges();
        }


        [TestInitialize]
        public void Initalize()
        {
            transaction = calc.Database.BeginTransaction();
        }
        [TestCleanup]
        public void Cleanup()
        {
            transaction?.Rollback();
            transaction?.Dispose();
            calc = null!;
        }

    }
}
