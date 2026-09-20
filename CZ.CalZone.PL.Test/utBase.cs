using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CZ.CalZone.PL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        protected CalZoneEntities calc;
        protected IDbContextTransaction? transaction;

        private static readonly object dbSync = new();
        private static bool databaseReady;

        private readonly IConfigurationRoot configuration;
        private readonly DbContextOptions<CalZoneEntities> options;

        protected utBase()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();
            options = new DbContextOptionsBuilder<CalZoneEntities>()
                .UseSqlServer(configuration.GetConnectionString("CalZoneConnection"))
                .UseLazyLoadingProxies()
                .Options;

            calc = new CalZoneEntities(options);
        }

        public List<T> LoadAll()
        {
            return calc.Set<T>().ToList();
        }

        public void Load(int expected)
        {
            Assert.AreEqual(expected, LoadAll().Count);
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
        public void Initialize()
        {
            calc = new CalZoneEntities(options);
            lock (dbSync)
            {
                if (!databaseReady)
                {
                    calc.Database.Migrate();
                    databaseReady = true;
                }
            }
            transaction = calc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            transaction?.Rollback();
            transaction?.Dispose();
            calc.Dispose();
        }
    }
}
