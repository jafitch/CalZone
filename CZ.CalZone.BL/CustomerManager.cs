namespace CZ.CalZone.BL
{
    public class CustomerManager : GenericManager<tblCustomer>
    {
        private readonly DbContextOptions<CalZoneEntities> _options;
        private readonly Microsoft.Extensions.Logging.ILogger _logger;

        public CustomerManager(DbContextOptions<CalZoneEntities> options, Microsoft.Extensions.Logging.ILogger logger) : base(options, logger)
        {
            _options = options;
            _logger = logger;
        }
        public async Task<Guid> InsertAsync(Customer customer, bool rollback = false)
        {
            try
            {
                tblCustomer row = Map<Customer, tblCustomer>(customer);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Customer customer, bool rollback = false)
        {
            try
            {
                tblCustomer row = Map<Customer, tblCustomer>(customer);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Customer>> LoadAsync()
        {
            try
            {
                List<Customer> rows = new List<Customer>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblCustomer, Customer>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<CalorieProgress> GetDailyProgressAsync(Guid customerId, DateTime date)
        {
            // 1. Load Customer
            var tblCustomerRow = await base.LoadByIdAsync(customerId);
            if (tblCustomerRow == null) throw new Exception("Customer not found");
            Customer customer = Map<tblCustomer, Customer>(tblCustomerRow);

            // 2. Fetch today's filtered entries with Food data already attached
            // Using 'options' and 'logger' inherited from GenericManager (fixes CS0103)
            EntryManager entryManager = new EntryManager(options, logger);
            var todaysEntries = await entryManager.GetDailyEntriesWithFoodAsync(customerId, date);

            // 3. Calculate and map to CalorieProgress (casting to int fixes CS0266)
            return new CalorieProgress
            {
                GoalCalories = customer.DailyCaloricIntake,
                CurrentCalories = todaysEntries.Sum(e => e.Food.Calories * e.Quantity),

                GoalProtein = (int)((customer.DailyCaloricIntake * 0.25) / 4.0),
                CurrentProtein = (int)todaysEntries.Sum(e => e.Food.Protein * e.Quantity),

                GoalCarbs = (int)((customer.DailyCaloricIntake * 0.50) / 4.0),
                CurrentCarbs = (int)todaysEntries.Sum(e => e.Food.Carbs * e.Quantity),

                GoalFats = (int)((customer.DailyCaloricIntake * 0.25) / 9.0),
                CurrentFats = (int)todaysEntries.Sum(e => e.Food.Fats * e.Quantity)
            };
        }
    }
    
}
