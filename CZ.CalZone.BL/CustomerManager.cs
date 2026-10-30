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


        public new async Task<Customer?> LoadByIdAsync(Guid id)
        {
            tblCustomer? row = await base.LoadByIdAsync(id);
            if (row == null)
                return null;

            return Map<tblCustomer, Customer>(row);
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

            
            return new CalorieProgress
            {
                GoalCalories = customer.DailyCaloricIntake,
                CurrentCalories = todaysEntries.Sum(e => e.Food.Calories * e.Quantity),

                GoalProtein = (customer.DailyCaloricIntake * 0.30) / 4.0,
                CurrentProtein = todaysEntries.Sum(e => e.Food.Protein * e.Quantity),

                GoalCarbs = (customer.DailyCaloricIntake * 0.40) / 4.0,
                CurrentCarbs = todaysEntries.Sum(e => e.Food.Carbs * e.Quantity),

                GoalFats = (customer.DailyCaloricIntake * 0.30) / 9.0,
                CurrentFats = todaysEntries.Sum(e => e.Food.Fats * e.Quantity)
            };
        }
    }
    
}
