namespace CZ.CalZone.BL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        public required CalZoneEntities dc;
        protected IDbContextTransaction? transaction;

        private IConfigurationRoot configuration;
        protected DbContextOptions<CalZoneEntities> options;
        protected readonly ILogger logger;


        public utBase()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();

            options = new DbContextOptionsBuilder<CalZoneEntities>()
                .UseSqlServer(configuration.GetConnectionString("CalZoneConnection"))
                .UseLazyLoadingProxies()
                .Options;

            dc = new CalZoneEntities(options);
        }

        [TestInitialize]
        public void Initialize()
        {
            transaction = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            transaction?.Rollback();
            transaction?.Dispose();
            dc = null!;
        }
    }
}
